using AdventOfCode.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AdventOfCode._2026;

public class Day3(string? input = null, ITestOutputHelper? outputHelper = null)
    : Solver(input, outputHelper) {
    protected override long SolvePartOne() {
        var l = Input.Lines();
        var w = l[0].Length;
        var h = l.Length;

        var grid = new bool[h, w];
        for (var y = 0; y < h; ++y)
        for (var x = 0; x < w; ++x)
            grid[y, x] = l[y][x] == '#';

        var squares = 0;

        for (var y = 0; y < h - 1; ++y)
        for (var x = 0; x < w - 1; ++x)
            if (grid[y, x])
                for (int s = 1, m = Math.Min(w - x, h - y); s < m; ++s)
                    if (grid[y + s, x] && grid[y + s, x + s] && grid[y, x + s])
                        ++squares;

        return squares;
    }

    protected override long SolvePartTwo() {
        var lines = Input.Lines();
        var w = lines[0].Length;
        var h = lines.Length;

        var grid = new bool[h, w];
        var trees = new List<(int x, int y)>();
        for (var y = 0; y < h; ++y)
        for (var x = 0; x < w; ++x) {
            grid[y, x] = lines[y][x] == '#';
            if (grid[y, x])
                trees.Add((x, y));
        }

        var squares = 0;
        var c = trees.Count;

        for (var i = 0; i < c - 1; ++i)
        for (var j = i + 1; j < c; ++j) {
            // compose the vector from the 'top-left' vertex to 'top-right'
            var dx = trees[j].x - trees[i].x;
            var dy = trees[j].y - trees[i].y;

            // ensure that TR is to the right and not up from TL
            // i.e. we are considering the unique square IJKL below,
            // not JKLI, KLIJ or LIJK
            //
            // .I...
            // ....J
            // .....
            // L....
            // ...K.
            if (dx <= 0 || dy < 0) continue;

            // compose point K, check bounds and whether it is a tree
            var k = (x: trees[j].x - dy, y: trees[j].y + dx);
            if (k.x < 0 || k.y < 0 || k.x >= w || k.y >= h || !grid[k.y, k.x]) continue;

            // and now the same for point L
            var l = (x: trees[i].x - dy, y: trees[i].y + dx);
            if (l.x < 0 || l.y < 0 || l.x >= w || l.y >= h || !grid[l.y, l.x]) continue;

            // we found a unique square
            squares++;
        }

        return squares;
    }


    private const string? ExampleInput1A =
        """
        #...#
        .....
        .....
        .....
        #...#
        """;

    private const string? ExampleInput1B =
        """
        .#..#
        .....
        .....
        .#..#
        .....
        """;

    private const string? ExampleInput1C =
        """
        .....
        .....
        .##..
        .##..
        .....
        """;

    private const string? ExampleInput1D =
        """
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """;

    private const string? ExampleInput2A =
        """
        #..#
        .##.
        .##.
        #..#
        """;

    private const string? ExampleInput2B =
        """
        #...#
        .....
        ..#.#
        .....
        #.#.#
        """;

    private const string? ExampleInput2C =
        """
        #...#..
        .......
        ..#...#
        .......
        #...#..
        .......
        ..#...#
        """;

    private const string? ExampleInput2D =
        """
        .##..
        .##.#
        .....
        #.##.
        ..##.
        """;

    private const string? ExampleInput3 =
        """
        #.#.#
        .....
        #.#.#
        .....
        #.#.#
        """;


    private const string? ExampleInput4 =
        """
        #####
        #####
        #####
        #####
        #####
        """;

    [Theory]
    [InlineData(ExampleInput1A, 1)]
    [InlineData(ExampleInput1B, 1)]
    [InlineData(ExampleInput1C, 1)]
    [InlineData(ExampleInput1D, 1)]
    [InlineData(ExampleInput2A, 2)]
    [InlineData(ExampleInput2B, 2)]
    [InlineData(ExampleInput2C, 2)]
    [InlineData(ExampleInput2D, 2)]
    [InlineData(ExampleInput3, 5)]
    [InlineData(ExampleInput4, 30)]
    public void SolvesPartOneExamples(string exampleInput, int expected) {
        var actual = new Day3(exampleInput, Output).SolvePartOne();
        Assert.Equal(expected, actual);
    }

    private const string? ExampleInput5A =
        """
        #...#
        .....
        .....
        .....
        #...#
        """;

    private const string? ExampleInput5B =
        """
        .#...
        ....#
        .....
        #....
        ...#.
        """;

    private const string? ExampleInput5C =
        """
        ..#..
        .....
        #...#
        .....
        ..#..
        """;

    private const string? ExampleInput5D =
        """
        ....#..
        .......
        #......
        .......
        ......#
        .......
        ..#....
        """;

    private const string? ExampleInput6A =
        """
        #..#..#
        .......
        .......
        #..#..#
        .......
        .......
        #..#..#
        """;

    private const string? ExampleInput6B =
        """
        ..#....
        ....#..
        .#....#
        ...#...
        #....#.
        ..#....
        ....#..
        """;

    private const string? ExampleInput7 =
        """
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """;

    private const string? ExampleInput8 =
        """
        #######
        #######
        #######
        #######
        #######
        #######
        #######
        """;

    [Theory]
    [InlineData(ExampleInput5A, 1)]
    [InlineData(ExampleInput5B, 1)]
    [InlineData(ExampleInput5C, 1)]
    [InlineData(ExampleInput5D, 1)]
    [InlineData(ExampleInput6A, 6)]
    [InlineData(ExampleInput6B, 6)]
    [InlineData(ExampleInput7, 5)]
    [InlineData(ExampleInput8, 196)]
    public void SolvesPartTwoExamples(string exampleInput, int expected) {
        var actual = new Day3(exampleInput, Output).SolvePartTwo();
        Assert.Equal(expected, actual);
    }
}