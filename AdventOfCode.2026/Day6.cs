using System.Text;
using AdventOfCode.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AdventOfCode._2026;

public class Day6(string? input = null, ITestOutputHelper? outputHelper = null)
    : Solver<string>(input, outputHelper) {
    private (int x, int y) fixedPosition1 = (47, 30);

    private (int x, int y) fixedPosition2 = (29, 59);

    private (int x, int y) fixedPosition3 = (56, 35);

    private int targetNode = 2026;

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

    protected override string SolvePartOne() {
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

        return furthestNode.ToString();
    }

    protected override string SolvePartTwo() {
        var nodes = Parse(Input);
        var placed = new Dictionary<int, (int x, int y)>();

        // start in a corner
        var corner = nodes.First(p => p.Value.Length == 2);
        placed.Add(corner.Key, (0, 0));

        // walk the edges
        WalkEdge(corner.Key, 0, 1);
        WalkEdge(corner.Key, 1, 0);

        // flood fill the rest, since 'left' and 'down' will be known
        //
        //    |
        //   [E]
        //    |    |
        //   [E]--[*]--
        //    |    |
        //   [C]--[E]--[E]--
        //
        var fillOrigin = nodes[corner.Value[0]].Intersect(nodes[corner.Value[1]]).Single(n => n != corner.Key);
        FloodFill(fillOrigin);

        // create lenses for each member of the symmetry group (i.e. each flip/rotation)
        Func<(int x, int y), (int x, int y)>[] lenses = [
            p => (p.x, p.y),
            p => (p.x, -p.y),
            p => (-p.x, p.y),
            p => (-p.x, -p.y),
            p => (p.y, p.x),
            p => (p.y, -p.x),
            p => (-p.y, p.x),
            p => (-p.y, -p.x),
        ];

        foreach (var lens in lenses) {
            // calculate the translation transform using node 1
            var translate = CreateTranslation(fixedPosition1, lens(placed[1]));

            // verify that nodes 2 and 3 are correctly located through this lens
            if (translate(lens(placed[2])) != fixedPosition2) continue;
            if (translate(lens(placed[3])) != fixedPosition3) continue;

            // for fun, render the grid!
            var replaced = placed.ToDictionary(p => p.Key, p => lens(p.Value));
            Trace.WriteLine(Render(replaced));

            // return the translated coordinates of the target node
            var target = translate(lens(placed[targetNode]));
            return $"{target.x},{target.y}";

            Func<(int x, int y), (int x, int y)> CreateTranslation((int x, int y) expected, (int x, int y) actual) =>
                p => (p.x + expected.x - actual.x, p.y + expected.y - actual.y);
        }

        throw new InvalidOperationException("Could not find orientation for those fixed coordinates");

        void WalkEdge(int current, int dx, int dy) {
            int x = 0, y = 0;

            while (true) {
                // find the next connected (not middle) piece
                var next = nodes[current].FirstOrDefault(n => nodes[n].Length < 4 && !placed.ContainsKey(n));
                if (next == 0) break;

                // place the edge
                placed.Add(next, (y += dy, x += dx));

                // stop at the corner
                if (nodes[next].Length == 2)
                    break;

                current = next;
            }
        }

        void FloodFill(int origin) {
            var wavefront = new Queue<int>();
            wavefront.Enqueue(origin);

            while (wavefront.TryDequeue(out var node)) {
                if (placed.ContainsKey(node)) continue;

                // find the 'top right' corner of this connected triple
                int x = 0, y = 0, c = 0;
                foreach (var connection in nodes[node]) {
                    if (!placed.TryGetValue(connection, out var place)) continue;

                    if (place.x > x) x = place.x;
                    if (place.y > y) y = place.y;
                    c++;
                }

                // only place if we found both connections
                if (c < 2) continue;

                placed.Add(node, (x, y));

                // enqueue the unplaced connections
                foreach (var connection in nodes[node])
                    if (!placed.ContainsKey(connection))
                        wavefront.Enqueue(connection);
            }
        }
    }

    private static StringBuilder Render(Dictionary<int, (int x, int y)> placed) {
        var minX = placed.Values.Min(p => p.x);
        var maxX = placed.Values.Max(p => p.x);
        var minY = placed.Values.Min(p => p.y);
        var maxY = placed.Values.Max(p => p.y);

        var labels = placed.ToDictionary(p => p.Value, p => p.Key);
        var labelWidth = (int)Math.Ceiling(Math.Log10(placed.Keys.Max()));
        if (labelWidth % 2 == 0) labelWidth++;
        var labelFormat = new string('0', labelWidth);
        var labelSpacer = new string(' ', (labelWidth - 1) / 2);
        labelSpacer = labelSpacer + "|" + labelSpacer;

        var sb = new StringBuilder(1024);
        for (var y = maxY; y >= minY; y--) {
            for (var x = minX; x <= maxX; x++) {
                if (x > minX) sb.Append("--");
                sb.Append(labels[(x, y)].ToString(labelFormat));
            }

            sb.Append('\n');

            if (y > minY) {
                for (var x = minX; x <= maxX; x++) {
                    if (x > minX) sb.Append("  ");
                    sb.Append(labelSpacer);
                }
            }

            sb.Append('\n');
        }

        return sb;
    }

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
        Assert.Equal("6", actual);
    }

    [Fact]
    public void SolvesPartTwoExample() {
        var solver = new Day6(ExampleInput, Output) {
            fixedPosition1 = (11, 20),
            fixedPosition2 = (10, 22),
            fixedPosition3 = (12, 20),
            targetNode = 7
        };

        var actual = solver.SolvePartTwo();
        Assert.Equal("12,22", actual);
    }

    [Fact]
    public void DrawsExample() {
        var buffer = new StringBuilderOutputHelper();

        var solver = new Day6(ExampleInput, buffer) {
            fixedPosition1 = (0, 1),
            fixedPosition2 = (2, 2),
            fixedPosition3 = (0, 0),
            targetNode = 6
        };

        var actual = solver.SolvePartTwo();
        var actualOutput = buffer.ToString();

        const string expectedOutput =
            """
            4--9--2
            |  |  |
            1--6--5
            |  |  |
            3--8--7
            """;

        Output.WriteLine(actualOutput);

        Assert.Equal("1,1", actual);
        Assert.Equal(expectedOutput.Read(), actualOutput.Read());
    }
}