using AdventOfCode.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AdventOfCode._2026;

public class Day7(string? input = null, ITestOutputHelper? outputHelper = null)
    : Solver<string>(input, outputHelper) {
    private interface IRelationship {
        string Concerns { get; }

        string[] DependsOn { get; }

        bool TryResolve(Dictionary<string, (int x, int y)> known);

        void Swap(string from, string to);
    }

    private class OffsetRelationship(string concerns, string origin, int dx, int dy)
        : IRelationship {
        public string Concerns { get; private set; } = concerns;

        public string[] DependsOn => [Origin];

        public string Origin { get; private set; } = origin;

        public int OffsetX { get; } = dx;

        public int OffsetY { get; } = dy;

        public bool TryResolve(Dictionary<string, (int x, int y)> known) {
            if (!known.TryGetValue(Origin, out var position)) return false;

            known[Concerns] = (position.x + OffsetX, position.y + OffsetY);
            return true;
        }

        public void Swap(string from, string to) {
            if (Concerns == from)
                Concerns = to;

            if (Origin == from)
                Origin = to;
        }

        public override string ToString() => $"{Concerns} is {OffsetX:+0;-0},{OffsetY:+0;-0} from {Origin}";
    }

    private class BetweenRelationship(string concerns, string dependsOnLeft, string dependsOnRight)
        : IRelationship {
        public string Concerns { get; private set; } = concerns;

        public string[] DependsOn => [DependsOnLeft, DependsOnRight];

        public string DependsOnLeft { get; private set; } = dependsOnLeft;

        public string DependsOnRight { get; private set; } = dependsOnRight;

        public bool TryResolve(Dictionary<string, (int x, int y)> known) {
            if (!known.TryGetValue(DependsOnLeft, out var positionLeft)) return false;
            if (!known.TryGetValue(DependsOnRight, out var positionRight)) return false;

            known[Concerns] = (
                (positionLeft.x + positionRight.x) >> 1,
                (positionLeft.y + positionRight.y) >> 1
            );
            return true;
        }

        public void Swap(string from, string to) {
            if (Concerns == from)
                Concerns = to;

            if (DependsOnLeft == from)
                DependsOnLeft = to;

            if (DependsOnRight == from)
                DependsOnRight = to;
        }

        public override string ToString() => $"{Concerns} is between {DependsOnLeft} and {DependsOnRight}";
    }

    private class ApartRelationship(string concerns, string dependsOnFirst, string dependsOnSecond)
        : IRelationship {
        public string Concerns { get; private set; } = concerns;

        public string[] DependsOn => [DependsOnFirst, DependsOnSecond];

        public string DependsOnFirst { get; private set; } = dependsOnFirst;

        public string DependsOnSecond { get; private set; } = dependsOnSecond;

        public bool TryResolve(Dictionary<string, (int x, int y)> known) {
            if (!known.TryGetValue(DependsOnFirst, out var position1)) return false;
            if (!known.TryGetValue(DependsOnSecond, out var position2)) return false;

            var dx = position2.x - position1.x;
            var dy = position2.y - position1.y;

            known[Concerns] = (
                position1.x + dx + dx,
                position1.y + dy + dy
            );
            return true;
        }

        public void Swap(string from, string to) {
            if (Concerns == from)
                Concerns = to;

            if (DependsOnFirst == from)
                DependsOnFirst = to;

            if (DependsOnSecond == from)
                DependsOnSecond = to;
        }

        public override string ToString() => $"{Concerns} is apart from {DependsOnFirst}->{DependsOnSecond}";
    }

    private static (Dictionary<string, (int x, int y)> locations, List<IRelationship> relationships)
        Parse(string input) {
        var locations = new Dictionary<string, (int x, int y)>();
        var relations = new List<IRelationship>();

        foreach (var line in input.Lines()) {
            var parts = line.Words();

            switch (parts[2]) {
                case "at":
                    // [0: concerns] is at [3: x,y]
                    var coords = parts[3].Split(',', 2).Ints();
                    locations[parts[0]] = (coords[0], coords[1]);
                    break;

                case "between":
                    // [0: middle] is between [3: left] and [5: right]
                    var middle = parts[0];
                    var left = parts[3];
                    var right = parts[5];
                    relations.Add(new BetweenRelationship(middle, left, right));

                    break;

                default:
                    // [0: concerns] is [2: +x,-y] from [4: origin]
                    var deltas = parts[2].Split(',', 2).Ints();
                    relations.Add(new OffsetRelationship(parts[0], parts[4], deltas[0], deltas[1]));

                    break;
            }
        }

        return (locations, relations);
    }

    private IEnumerable<IRelationship> GetDeductions(ICollection<IRelationship> relationships) {
        var symmetries = relationships.Union(GetSymmetries(relationships)).ToArray();
        var deductions = new List<IRelationship>();
        
        // iterate the relations in pairs
        foreach (var group in symmetries.GroupBy(r => r.Concerns)) {
            var relations = group.ToArray();
            if (relations.Length < 2) continue;
            
            for (int i = 0, ci = relations.Length - 1; i < ci; ++i) {
                for (int j = i + 1, cj = relations.Length; j < cj; ++j) {

                    if (relations[i] is OffsetRelationship o1 && relations[j] is OffsetRelationship o2) {
                        // A->C is o1
                        // B->C is o2

                        // so B is (A->C,C->B) from A
                        deductions.Add(new OffsetRelationship(
                            o2.Origin,
                            o1.Origin,
                            o1.OffsetX - o2.OffsetX,
                            o1.OffsetY - o2.OffsetY));

                        // and A is (B->C,C->A) from B
                        deductions.Add(new OffsetRelationship(
                            o1.Origin,
                            o2.Origin,
                            o2.OffsetX - o1.OffsetX,
                            o2.OffsetY - o1.OffsetY));
                    }

                }
            }
        }

        // look for parallelograms
        var rs = symmetries.Union(deductions).DistinctBy(d => d.ToString()).ToArray();
        var betweens = rs.OfType<BetweenRelationship>().ToArray();
        var parallels = 
            rs
                .OfType<OffsetRelationship>()
                .Where(or => or.Concerns != or.Origin)
                .GroupBy(or => (or.OffsetX, or.OffsetY))
                .Where(g => g.Count() > 1);

        foreach (var group in parallels) {
            var relations = group.ToArray();
            if (relations.Length < 2) continue;
            
            for (int i = 0, ci = relations.Length - 1; i < ci; ++i) {
                for (int j = i + 1, cj = relations.Length; j < cj; ++j) {
                    var o1 = relations[i];
                    var o2 = relations[j];

                    var b1 = betweens.FirstOrDefault(r =>
                        r.DependsOnLeft == o1.Origin && r.DependsOnRight == o2.Origin);
                    
                    var b2 = betweens.FirstOrDefault(r =>
                        r.DependsOnLeft == o1.Concerns && r.DependsOnRight == o2.Concerns);

                    if (b1 == null || b2 == null) continue;

                    deductions.Add(new OffsetRelationship(
                        b2.Concerns,
                        b1.Concerns,
                        o1.OffsetX,
                        o1.OffsetY
                        ));
                }
            }
        }
        
        return symmetries.Union(deductions);
    }

    private static IEnumerable<IRelationship> GetSymmetries(IEnumerable<IRelationship> relationships) {
        foreach (var relationship in relationships) {
            if (relationship is OffsetRelationship offset)
                yield return new OffsetRelationship(offset.Origin, offset.Concerns, -offset.OffsetX, -offset.OffsetY);

            if (relationship is BetweenRelationship between) {
                yield return new BetweenRelationship(between.Concerns, between.DependsOnRight, between.DependsOnLeft);
                
                // [Left] --> [Concerns] --> [Right] 
                yield return new ApartRelationship(between.DependsOnRight, between.DependsOnLeft, between.Concerns);
                yield return new ApartRelationship(between.DependsOnLeft, between.DependsOnRight, between.Concerns);
            }
        }
    }

    private static int InferenceScore(string target, Dictionary<string, (int x, int y)> locations,
        ILookup<string, IRelationship> lookup) {
        var distances = locations.ToDictionary(p => p.Key, _ => 0);

        if (distances.ContainsKey(target))
            return 0;

        // establish our first concern
        var concerns = new HashSet<string> { target };
        var stack = new Stack<string>();
        stack.Push(target);

        // seek out all the dependencies we are interested in
        var lastLocation = string.Empty;
        while (stack.TryPeek(out var location)) {
            if (lastLocation == location)
                return -1;

            lastLocation = location;
            foreach (var relation in lookup[location]) {
                var d = int.MaxValue;

                if (relation.DependsOn.Length == 1)
                    if (distances.TryGetValue(relation.DependsOn[0], out var d0))
                        d = 1 + d0;
                    else if (concerns.Add(relation.DependsOn[0]))
                        stack.Push(relation.DependsOn[0]);

                if (relation.DependsOn.Length == 2) {
                    var has1 = distances.TryGetValue(relation.DependsOn[0], out var d1);
                    var has2 = distances.TryGetValue(relation.DependsOn[1], out var d2);

                    if (has1 && has2)
                        d = 1 + Math.Max(d1, d2);

                    if (!has1 && concerns.Add(relation.DependsOn[0]))
                        stack.Push(relation.DependsOn[0]);

                    if (!has2 && concerns.Add(relation.DependsOn[1]))
                        stack.Push(relation.DependsOn[1]);
                }

                if (d != int.MaxValue) {
                    distances[location] = d;
                    stack.Pop();
                }
            }
        }

        return distances[target];
    }

    protected override string SolvePartOne() {
        var (locations, instructions) = Parse(Input);
        var lookup = instructions.ToLookup(i => i.Concerns, i => i);
        const string target = "SHOVEL";

        // establish our first concern
        var concerns = new HashSet<string> { target };
        var q = new Queue<string>();
        q.Enqueue(target);

        // seek out all the dependencies we are interested in
        while (q.TryDequeue(out var location))
            foreach (var dependsOn in lookup[location].SelectMany(d => d.DependsOn))
                if (!locations.ContainsKey(dependsOn) && concerns.Add(dependsOn))
                    q.Enqueue(dependsOn);

        // print a trace of our scope
        foreach (var concern in concerns)
            Trace.WriteLine($"Interested in {concern}: {string.Join("; ", lookup[concern].Select(l => l.ToString()))}");

        // now loop over the relationships, resolving when dependencies come available
        var totalLocations = locations.Count + concerns.Count;
        var scope = concerns.SelectMany(c => lookup[c]).ToArray();
        var trashcan = new List<IRelationship>();
        var i = 0;
        while (true) {
            Trace.WriteLine();
            Trace.WriteLine(
                $"Resolution pass #{++i}: inference distance = {InferenceScore(target, locations, lookup)}. ({locations.Count}/{totalLocations}) locations known, {scope.Length} relations remaining.");

            foreach (var relationship in scope) {
                if (!relationship.TryResolve(locations)) continue;

                Trace.WriteLine($"...resolved {relationship.Concerns} ({relationship})");
                trashcan.Add(relationship);
            }

            if (trashcan.Count == 0)
                break;

            scope = [.. scope.Except(trashcan)];
            trashcan.Clear();
        }

        // look up the target
        var targetLocation = locations[target];
        return $"{targetLocation.x},{targetLocation.y}";
    }

    protected override string SolvePartTwo() {
        var (locations, instructions) = Parse(Input);
        var relationships = GetDeductions(instructions).ToArray();

        const string target = "X";
        while (true) {
            // generate new knowledge (identities)
            var identities = new HashSet<(string, string)>();
            foreach (var relationsGroup in relationships.GroupBy(r => r.Concerns).Where(g => g.Count() > 1)) {
                var relations = relationsGroup.ToArray(); // OrderBy(r => r is OffsetRelationship ? 1 : 2)

                // iterate the relations in pairs
                for (int i = 0, ci = relations.Length - 1; i < ci; ++i) {
                    for (int j = i + 1, cj = relations.Length; j < cj; ++j) {
                        if (relations[i] is OffsetRelationship o1 && relations[j] is OffsetRelationship o2) {
                            // if [Concerns] is the same offset from [A] and [B], then [A] = [B]
                            if (o1.OffsetX == o2.OffsetX && o1.OffsetY == o2.OffsetY)
                                identities.Add((o1.Origin, o2.Origin));
                        }

                        if (relations[i] is BetweenRelationship b1 && relations[j] is BetweenRelationship b2) {
                            // if [A]->[C]->[X] and [A]->[C]->[Y] then [X] = [Y]
                            if (b1.DependsOnLeft == b2.DependsOnLeft)
                                identities.Add((b1.DependsOnRight, b2.DependsOnRight));

                            // if [X]->[C]->[B] and [Y]->[C]->[B] then [X] = [Y]
                            if (b1.DependsOnRight == b2.DependsOnRight)
                                identities.Add((b1.DependsOnLeft, b2.DependsOnLeft));
                        }

                        if (relations[i] is ApartRelationship a1 && relations[j] is ApartRelationship a2) {
                            // if [A]->[X]->[C] and [A]->[Y]->[C] then [X] = [Y]
                            if (a1.DependsOnFirst == a2.DependsOnFirst)
                                identities.Add((a1.DependsOnSecond, a2.DependsOnSecond));

                            // if [X]->[B]->[C] and [Y]->[B]->[C] then [X] = [Y]
                            if (a1.DependsOnSecond == a2.DependsOnSecond)
                                identities.Add((a1.DependsOnFirst, a2.DependsOnFirst));
                        }
                    }
                }
            }

            // compose swaps, ensuring X is always on the left hand side
            var swaps = identities
                .Where(i => i.Item1 != i.Item2)
                .Select(i => 
                    i.Item1 == target ? i :
                        i.Item2 == target ? (i.Item2, i.Item1) :
                        string.CompareOrdinal(i.Item2, i.Item1) < 0 ? (i.Item2, i.Item1) : i)
                .ToArray();

            var touches = new HashSet<string>();
            var newSwaps = new List<(string, string)>();
            foreach (var s1 in swaps)
                if (touches.Add(s1.Item1) && touches.Add(s1.Item2))
                    newSwaps.Add(s1);

            swaps = [.. newSwaps];
            
            if (swaps.Length == 0)
                break;
            // else
            //     Trace.WriteLine($"Found {swaps.Length} swaps");

            foreach (var s in swaps)
                if (locations.TryGetValue(s.Item2, out var l))
                    locations[s.Item1] = l;

            // foreach (var swap in swaps)
            //     Trace.WriteLine($"Swap {swap.Item2}->{swap.Item1}");
            
            foreach (var relationship in relationships)
            foreach (var swap in swaps)
                relationship.Swap(swap.Item2, swap.Item1);

            var size = 0;
            while (size != relationships.Length) {
                size = relationships.Length; 
                relationships = [.. GetDeductions(relationships).DistinctBy(i => i.ToString())];
            }
        }

        var size2 = 0;
        while (size2 != relationships.Length) {
            size2 = relationships.Length; 
            relationships = [.. GetDeductions(relationships).DistinctBy(i => i.ToString())];
        }
        
        var lookup = relationships.ToLookup(i => i.Concerns, i => i);

        // now loop over the relationships, resolving when dependencies come available
        var totalLocations = lookup.Count;
        var scope = lookup.SelectMany(p => p).ToArray();
        var trashcan = new List<IRelationship>();
        var pass = 0;
        while (true) {
            Trace.WriteLine();
            Trace.WriteLine(
                $"Resolution pass #{++pass}: inference distance = {InferenceScore(target, locations, lookup)}. ({locations.Count}/{totalLocations}) locations known, {scope.Length} relations remaining.");

            foreach (var relationship in scope) {
                if (!relationship.TryResolve(locations)) continue;

                Trace.WriteLine($"...resolved {relationship.Concerns} ({relationship})");
                trashcan.Add(relationship);
            }

            if (trashcan.Count == 0)
                break;

            scope = [.. scope.Except(trashcan)];
            trashcan.Clear();
        }

        // look up the target
        var targetLocation = locations[target];
        return $"{targetLocation.x},{targetLocation.y}";
    }

    private const string? ExampleInput =
        """
        A is at 10606,13707
        B is +17,-161 from A
        C is -91,+60 from D
        E is at 10379,13888
        G is +0,-0 from H
        SHOVEL is between F and C
        F is at 9960,13817
        D is between E and B
        """;
    
    [Fact]
    public void ParsesExampleCorrectly() {
        var (locations, relations) = Parse(ExampleInput!);

        Assert.Equal(3, locations.Count);
        Assert.Equal((10606, 13707), locations["A"]);
        Assert.Equal((10379, 13888), locations["E"]);
        Assert.Equal((9960, 13817), locations["F"]);

        Assert.Equal(5, relations.Count);
        Assert.Equal("B is +17,-161 from A", relations[0].ToString());
        Assert.Equal("C is -91,+60 from D", relations[1].ToString());
        Assert.Equal("G is +0,+0 from H", relations[2].ToString());
        Assert.Equal("SHOVEL is between F and C", relations[3].ToString());
        Assert.Equal("D is between E and B", relations[4].ToString());
    }

    [Fact]
    public void MakesDeductionsCorrectly() {
        var (_, relationships) = Parse(ExampleInput!);
        var deductions = GetDeductions(relationships).ToArray();

        Assert.Equal(7, deductions.Length);
        Assert.Equal("A is -17,+161 from B", deductions[0].ToString());
        Assert.Equal("D is +91,-60 from C", deductions[1].ToString());
        Assert.Equal("H is +0,+0 from G", deductions[2].ToString());
        Assert.Equal("C is apart from F->SHOVEL", deductions[3].ToString());
        Assert.Equal("F is apart from C->SHOVEL", deductions[4].ToString());
        Assert.Equal("B is apart from E->D", deductions[5].ToString());
        Assert.Equal("E is apart from B->D", deductions[6].ToString());
    }

    [Fact]
    public void SolvesPartOneExample() {
        var actual = new Day7(ExampleInput, Output).SolvePartOne();
        Assert.Equal("10185,13797", actual);
    }
}