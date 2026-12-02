using AdventOfCode.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AdventOfCode._2026;

public class Day2(string? input = null, ITestOutputHelper? outputHelper = null)
    : Solver(input, outputHelper) {
    private static int[] Parse(string input) => [
        .. input.ToCharArray()
            .Select(c => c switch {
                'r' => 0,
                'o' => 1,
                'y' => 2,
                'g' => 3,
                'b' => 4,
                'v' => 5,
                _ => throw new ArgumentOutOfRangeException(nameof(c), c, null)
            })
    ];
    
    protected override long SolvePartOne() {
        var position = 0;
        var distance = 0;

        foreach (var instruction in Parse(Input)) {
            if (position >= instruction)
                distance += 6 - position + instruction;
            else
                distance += instruction - position;

            position = instruction;
        }

        return distance;
    }

    protected override long SolvePartTwo() => throw new NotImplementedException("Solve part 1 first");

    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void SolvesPartOneExample(string input, int expected) {
        var actual = new Day2(input, Output).SolvePartOne();
        Assert.Equal(expected, actual);
    }
}