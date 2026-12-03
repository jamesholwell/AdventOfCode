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

    protected override long SolvePartTwo() => throw new NotImplementedException("Solve part 1 first");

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
}