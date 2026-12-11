using AdventOfCode.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AdventOfCode._2026;

public class Day11(string? input = null, ITestOutputHelper? outputHelper = null)
    : Solver(input, outputHelper) {
    private enum Operator {
        Add,
        Subtract
    }

    private enum Condition {
        None,
        LessThan,
        GreaterThan
    }

    /// <remarks>
    ///  0   1      2        3        4      5  6      7      8    
    ///  acc = [acc+/val-] [+/-] [+val/-acc] if acc [lt/gt] [val]
    /// </remarks>
    private static IEnumerable<(Operator op, long value, Condition cond, long condValue)> Parse(string input) {
        foreach (var line in input.Lines()) {
            var parts = line.Words();
            var op = parts[3] == "+" ? Operator.Add : Operator.Subtract;
            var value = long.Parse(op == Operator.Add ? parts[4] : parts[2]);

            if (parts.Length == 5)
                yield return (op, value, Condition.None, 0);
            else
                yield return (op, value,
                    parts[7] == "<" ? Condition.LessThan : Condition.GreaterThan,
                    long.Parse(parts[8]));
        }
    }

    protected override long SolvePartOne() {
        var acc = 2026L;

        foreach (var instruction in Parse(Input)) {
            if (instruction.cond == Condition.GreaterThan && acc <= instruction.condValue
                || instruction.cond == Condition.LessThan && acc >= instruction.condValue)
                continue;

            if (instruction.op == Operator.Add)
                acc += instruction.value;
            else
                acc = instruction.value - acc;
        }

        return acc;
    }

    protected override long SolvePartTwo() => throw new NotImplementedException("Solve part 1 first");

    private const string? ExampleInput =
        """
        acc = acc + 48 if acc < 460
        acc = 1538 - acc
        acc = 2109 - acc if acc > 1055
        acc = acc + 513
        acc = acc + -8 if acc > 1554
        acc = 3937 - acc
        acc = 4773 - acc if acc > 2385
        acc = acc + 1 if acc > 2380
        acc = 4765 - acc if acc < 2382
        acc = acc + -1 if acc < 2384
        acc = 4769 - acc if acc < 2385
        acc = acc + -359
        """;

    [Fact]
    public void ParsesExampleInputCorrectly() {
        var instructions = Parse(ExampleInput!).ToArray();

        Assert.Equal((Operator.Add, 48, Condition.LessThan, 460), instructions[0]);
        Assert.Equal((Operator.Subtract, 1538, Condition.None, 0), instructions[1]);
        Assert.Equal((Operator.Subtract, 2109, Condition.GreaterThan, 1055), instructions[2]);
        Assert.Equal((Operator.Add, 513, Condition.None, 0), instructions[3]);
        Assert.Equal((Operator.Add, -8, Condition.GreaterThan, 1554), instructions[4]);
    }

    [Fact]
    public void SolvesPartOneExample() {
        var actual = new Day11(ExampleInput, Output).SolvePartOne();
        Assert.Equal(3545, actual);
    }
}