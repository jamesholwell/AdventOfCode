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

    /// <remarks>p is zero indexed, i.e. puzzle position 1 maps to p 0</remarks>
    private static (int step, int offset) GetStepOffset(int seedLength, long p) {
        if (p < seedLength)
            return (0, (int)p);

        // remove the seed length to find only the step part
        p -= seedLength;

        // solve the quadratic p = 1/2(s)(s + 1)
        var step = (int)Math.Floor(0.5 * (Math.Sqrt(1 + 8 * p) - 1));
        var boundary = ((long)step * (step + 1)) >> 1;
        var offset = p - boundary;

        return (step + 1, (int)offset);
    }

    protected override string SolvePartTwo() {
        var (seed, originalStart, length) = Parse(Input);
        var start = 100000000000000L + originalStart;
        var seedLength = seed.Length;

        var output = new char[length];
        for (var i = 0; i < length; ++i) {
            // establish our position p (zero indexed)
            var p = start + i - 1;

            // calculate the current step and offset from the step boundary
            var (step, offset) = GetStepOffset(seedLength, p);

            // reposition to the original location for this character
            // noting that the character at [step] + ([step] - 1 - [offset]) is mapped to [boundary] + [offset]
            while (step > 0) {
                p = step + step - 2 - offset;
                (step, offset) = GetStepOffset(seedLength, p);
            }

            // eventually we get to step zero, and the offset is position in the word
            output[i] = seed[(int)p];
        }

        return new string(output);
    }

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

    [Theory]
    [InlineData(0, 4, 0)]
    [InlineData(5, 5, 1)]
    [InlineData(6, 7, 2)]
    [InlineData(8, 10, 3)]
    [InlineData(11, 14, 4)]
    public void CalculatesStepOffsetCorrectly(int left, int right, int expected) {
        var (seed, _, _) = Parse(ExampleInput!);
        var seedLength = seed.Length;

        for (var p = left; p <= right; ++p)
            Assert.Equal((expected, p - left), GetStepOffset(seedLength, p));
    }

    [Fact]
    public void SolvesPartTwoExample() {
        var actual = new Day8(ExampleInput, Output).SolvePartTwo();
        Assert.Equal("edebcaac", actual);
    }
}