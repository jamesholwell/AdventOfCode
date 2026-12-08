using AdventOfCode.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AdventOfCode._2026;

public class Day8(string? input = null, ITestOutputHelper? outputHelper = null)
    : Solver<string>(input, outputHelper) {
    private (string seed, int start, int length) Parse(string input) {
        var lines = input.Lines();

        return (
            lines[0]["Seed: ".Length..],
            int.Parse(lines[1]["Password start: ".Length..]),
            int.Parse(lines[2]["Password length: ".Length..])
        );
    }

    protected override string SolvePartOne() {
        var (seed, start, length) = Parse(Input);
        var buffer = new char[start + length];
        seed.ToCharArray().CopyTo(buffer, 1); // note: 1-indexed

        int step = 0, position = seed.Length + 1;
        while (position < buffer.Length) {
            ++step;
            for (var i = (step << 1) - 1; i >= step; --i) {
                buffer[position++] = buffer[i];
                if (position == buffer.Length) break;
            }
        }

        return new string(buffer[start..(start + length)]);
    }

    protected override string SolvePartTwo() => throw new NotImplementedException("Solve part 1 first");

    private const string? ExampleInput =
        """
        Seed: abcde
        Password start: 60
        Password length: 8
        """;

    [Fact]
    public void ParsesExampleCorrectly() {
        var (seed, start, length) = Parse(ExampleInput!);

        Assert.Equal("abcde", seed);
        Assert.Equal(60, start);
        Assert.Equal(8, length);
    }

    [Fact]
    public void SolvesPartOneExample() {
        var actual = new Day8(ExampleInput, Output).SolvePartOne();
        Assert.Equal("dceacbed", actual);
    }
}