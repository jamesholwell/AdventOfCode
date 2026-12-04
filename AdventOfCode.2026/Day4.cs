using AdventOfCode.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AdventOfCode._2026;

public class Day4(string? input = null, ITestOutputHelper? outputHelper = null)
    : Solver(input, outputHelper) {
    private int Solve(string s) {
        var ia = new ReadOnlySpan<char>(s.ToCharArray());

        for (int i = 1, c = ia.Length; i < c; ++i)
            if (CanSolve(ia, [.. ia[..i]]))
                return i;

        return ia.Length;
    }

    private bool CanSolve(ReadOnlySpan<char> barcode, char[] instructions) {
        for (int i = 0, c = barcode.Length, m = instructions.Length; i < c; ++i)
            if (barcode[i] != '?' && barcode[i] != instructions[i % m])
                if (instructions[i % m] == '?')
                    instructions[i % m] = barcode[i];
                else
                    return false;

        return true;
    }

    protected override long SolvePartOne() => Input.Lines().Select(Solve).Sum();

    protected override long SolvePartTwo() => Solve(Input.Replace("\n", ""));

    private const string? ExampleInput =
        """
        rgbrgbrgbr
        ?rv
        o??v???y
        ??bg?v??
        ??b?????
        ???
        """;

    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    [InlineData("??bg?v??", 4)]
    [InlineData("??b?????", 1)]
    [InlineData("???", 1)]
    public void SolvesPartOneIndividualExamples(string input, int expected) {
        var actual = Solve(input);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void SolvesPartOneExample() {
        var actual = new Day4(ExampleInput, Output).SolvePartOne();
        Assert.Equal(16, actual);
    }

    private const string? ExampleInput2 =
        """
        rro??
        ?g
        ?g???
        ??r?????
        ??g?
        ??
        yy?v?o
        ???v
        b?g??
        ?y??v?or
        ????r?o
        ??
        ?????
        ?r??v?r
        """;

    [Fact]
    public void SolvesPartTwoExample() {
        var actual = new Day4(ExampleInput2, Output).SolvePartTwo();
        Assert.Equal(16, actual);
    }
}