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
    }

    private class OffsetRelationship(string concerns, string dependsOn, int dx, int dy) : IRelationship {
        public string Concerns => concerns;

        public string[] DependsOn => [dependsOn];

        public string Origin => dependsOn;

        public int OffsetX => dx;

        public int OffsetY => dy;

        public bool TryResolve(Dictionary<string, (int x, int y)> known) {
            if (!known.TryGetValue(dependsOn, out var position)) return false;

            known[concerns] = (position.x + dx, position.y + dy);
            return true;
        }

        public override string ToString() => $"{concerns} is {dx:+0;-0},{dy:+0;-0} from {dependsOn}";
    }

    private class BetweenRelationship(string concerns, string dependsOnLeft, string dependsOnRight) : IRelationship {
        public string Concerns => concerns;

        public string[] DependsOn => [dependsOnLeft, dependsOnRight];

        public string DependsOnLeft => dependsOnLeft;

        public string DependsOnRight => dependsOnRight;

        public bool TryResolve(Dictionary<string, (int x, int y)> known) {
            if (!known.TryGetValue(dependsOnLeft, out var positionLeft)) return false;
            if (!known.TryGetValue(dependsOnRight, out var positionRight)) return false;

            known[concerns] = (
                (positionLeft.x + positionRight.x) >> 1,
                (positionLeft.y + positionRight.y) >> 1
            );
            return true;
        }

        public override string ToString() => $"{concerns} is between {dependsOnLeft} and {dependsOnRight}";
    }

    private class ApartRelationship(string concerns, string dependsOnFirst, string dependsOnSecond) : IRelationship {
        public string Concerns => concerns;

        public string[] DependsOn => [dependsOnFirst, dependsOnSecond];

        public string DependsOnFirst => dependsOnFirst;

        public string DependsOnSecond => dependsOnSecond;

        public bool TryResolve(Dictionary<string, (int x, int y)> known) {
            if (!known.TryGetValue(dependsOnFirst, out var position1)) return false;
            if (!known.TryGetValue(dependsOnSecond, out var position2)) return false;

            var dx = position2.x - position1.x;
            var dy = position2.y - position1.y;

            known[concerns] = (
                position1.x + dx + dx,
                position1.y + dy + dy
            );
            return true;
        }

        public override string ToString() => $"{concerns} is apart from {dependsOnFirst}->{dependsOnSecond}";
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

    private static IEnumerable<IRelationship> GetDeductions(IEnumerable<IRelationship> relationships) {
        foreach (var relationship in relationships) {
            if (relationship is OffsetRelationship offset)
                yield return new OffsetRelationship(offset.Origin, offset.Concerns, -offset.OffsetX, -offset.OffsetY);

            if (relationship is BetweenRelationship between) {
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
        var deductions = GetDeductions(instructions);
        var lookup = instructions.Concat(deductions).ToLookup(i => i.Concerns, i => i);

        const string target = "X";

        if (InferenceScore(target, locations, lookup) == -1)
            throw new InvalidOperationException($"No path to inferring location of {target}");

        // now loop over the relationships, resolving when dependencies come available
        var totalLocations = lookup.Count;
        var scope = lookup.SelectMany(p => p).ToArray();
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