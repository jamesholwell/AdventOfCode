using AdventOfCode.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AdventOfCode._2026;

public class Day6(string? input = null, ITestOutputHelper? outputHelper = null)
    : Solver(input, outputHelper) {
    private static Dictionary<int, int[]> Parse(string input) {
        var nodes = new Dictionary<int, List<int>>();

        foreach (var line in input.Lines()) {
            var parts = line.Split('-', 2);
            var node = int.Parse(parts[0]);
            if (!nodes.ContainsKey(node))
                nodes[node] = [];

            var connections = parts[1].Split(',').Select(int.Parse);

            foreach (var connection in connections) {
                if (!nodes.ContainsKey(connection))
                    nodes[connection] = [];

                nodes[node].Add(connection);
                nodes[connection].Add(node);
            }
        }

        return nodes.OrderBy(k => k.Key).ToDictionary(n => n.Key, n => n.Value.Order().ToArray());
    }

    protected override long SolvePartOne() {
        var nodes = Parse(Input);

        // find the corners
        var corners = nodes.Where(p => p.Value.Length == 2).ToArray();
        if (corners.Length != 4)
            throw new InvalidOperationException("It's a funny kind of square that doesn't have 4 corners");

        // set up the 'flood fill' distance search
        var distances = new Dictionary<int, int>();
        var queue = new Queue<int>();
        for (var i = 0; i < 4; ++i) {
            queue.Enqueue(corners[i].Key);
            distances[corners[i].Key] = 0;
        }

        // set up the tracker for most distant node
        var furthestDistance = 0;
        var furthestNode = 0;

        // execute the 'flood fill'
        while (queue.TryDequeue(out var node)) {
            var nextDistance = distances[node] + 1;

            foreach (var connection in nodes[node]) {
                // if not seen, set the distances and queue for exploration
                if (!distances.TryAdd(connection, nextDistance)) continue;
                queue.Enqueue(connection);

                // update the pointer to the furthest node
                if (nextDistance <= furthestDistance) continue;
                furthestDistance = nextDistance;
                furthestNode = connection;
            }
        }

        return furthestNode;
    }

    protected override long SolvePartTwo() => throw new NotImplementedException("Solve part 1 first");

    private const string? ExampleInput =
        """
        7-8
        6-9,8
        1-4,6
        5-7,6,2
        9-2,4
        3-1
        8-3
        """;

    [Fact]
    public void ParsesExampleCorrectly() {
        var actual = Parse(ExampleInput!);
        Assert.Equal(9, actual.Count);

        // non-static constant arrays throw a compiler warning
#pragma warning disable CA1861
        Assert.Equal(new[] { 3, 4, 6 }, actual[1]);
        Assert.Equal(new[] { 5, 9 }, actual[2]);
        Assert.Equal(new[] { 1, 8 }, actual[3]);
        Assert.Equal(new[] { 1, 9 }, actual[4]);
        Assert.Equal(new[] { 2, 6, 7 }, actual[5]);
        Assert.Equal(new[] { 1, 5, 8, 9 }, actual[6]);
        Assert.Equal(new[] { 5, 8 }, actual[7]);
        Assert.Equal(new[] { 3, 6, 7 }, actual[8]);
        Assert.Equal(new[] { 2, 4, 6 }, actual[9]);
#pragma warning restore CA1861
    }

    [Fact]
    public void SolvesPartOneExample() {
        var actual = new Day6(ExampleInput, Output).SolvePartOne();
        Assert.Equal(6, actual);
    }
}