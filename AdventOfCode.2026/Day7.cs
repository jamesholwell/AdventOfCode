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

    private static (Dictionary<string, (int x, int y)> locations, List<IRelationship> relationships)
        Parse(string input) {
        var locations = new Dictionary<string, (int x, int y)>();
        var relations = new List<IRelationship>();

        foreach (var line in input.Lines()) {
            var parts = line.Words();

            switch (parts[2]) {
                case "at":
                    var coords = parts[3].Split(',', 2).Ints();
                    locations[parts[0]] = (coords[0], coords[1]);
                    break;

                case "between":
                    relations.Add(new BetweenRelationship(parts[0], parts[3], parts[5]));
                    break;

                default:
                    var deltas = parts[2].Split(',', 2).Ints();
                    relations.Add(new OffsetRelationship(parts[0], parts[4], deltas[0], deltas[1]));
                    break;
            }
        }

        return (locations, relations);
    }

    protected override string SolvePartOne() {
        var (locations, instructions) = Parse(Input);
        var lookup = instructions.ToLookup(i => i.Concerns, i => i);

        // establish our first concern
        var concerns = new HashSet<string> { "SHOVEL" };
        var q = new Queue<string>();
        q.Enqueue("SHOVEL");

        // seek out all the dependencies we are interested in
        while (q.TryDequeue(out var location))
            foreach (var dependsOn in lookup[location].SelectMany(d => d.DependsOn))
                if (!locations.ContainsKey(dependsOn) && concerns.Add(dependsOn))
                    q.Enqueue(dependsOn);

        // note that .Single() seems to hold true for my real input too
        foreach (var concern in concerns)
            Trace.WriteLine($"Interested in {concern}: {lookup[concern].Single()}");

        // now loop over the relationships, resolving when dependencies come available 
        var scope = concerns.SelectMany(c => lookup[c]).ToArray();
        while (true) {
            var trashcan =
                scope.Where(c => c.TryResolve(locations)).ToArray();

            if (trashcan.Length == 0)
                break;

            scope = scope.Except(trashcan).ToArray();
        }

        // look up the shovel
        var shovelLocation = locations["SHOVEL"];
        return $"{shovelLocation.x},{shovelLocation.y}";
    }

    protected override string SolvePartTwo() => throw new NotImplementedException("Solve part 1 first");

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
    public void SolvesPartOneExample() {
        var actual = new Day7(ExampleInput, Output).SolvePartOne();
        Assert.Equal("10185,13797", actual);
    }
}