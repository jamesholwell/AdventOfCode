using AdventOfCode.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AdventOfCode._2026;

public class Day1(string? input = null, ITestOutputHelper? outputHelper = null)
    : Solver(input, outputHelper) {
    protected override long SolvePartOne() =>
        Input.Ints()
             .GroupBy(b => b)
             .Select(g => (id: g.Key, count: g.Count()))
             .OrderByDescending(p => p.count)
             .Take(3)
             .Select(p => p.id)
             .Aggregate((i, j) => i * j);

    protected override long SolvePartTwo() => throw new NotImplementedException("Solve part 1 first");

    private const string? ExampleInput =
        """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """;

    [Fact]
    public void SolvesPartOneExample() {
        var actual = new Day1(ExampleInput, Output).SolvePartOne();
        Assert.Equal(186276, actual);
    }
}