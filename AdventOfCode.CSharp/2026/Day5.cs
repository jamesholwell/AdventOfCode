using AdventOfCode.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AdventOfCode.CSharp._2026;

public class Day5(string? input = null, ITestOutputHelper? outputHelper = null)
    : Solver(input, outputHelper) {
    private static IButton[] Parse(string input) => [.. input.Words().Select(ParseButton)];

    private static IButton ParseButton(string button) {
        button = button.Trim('[', ']');

        if (button == "oct")
            return new OctalButton();

        if (button == "bksp")
            return new BackspaceButton();

        if (button[0] == '*')
            return new MultiplyButton(int.Parse(button[1..]));

        if (button[0] == '/')
            return new DivideButton(int.Parse(button[1..]));

        if (button is [_, '-', '>', _])
            return new ReplaceButton(int.Parse(button[0].ToString()), int.Parse(button[3].ToString()));

        return new AppendButton(int.Parse(button));
    }

    protected override long SolvePartOne() {
        var buttons = Parse(Input);
        var times = new HashSet<int> { 0 };

        for (var push = 0; push < 3; push++) {
            var copyTimes = times.ToArray();
            foreach (var currentValue in copyTimes)
            foreach (var button in buttons)
                times.Add(button.Press(currentValue));
        }

        return times.Sum();
    }

    protected override long SolvePartTwo() {
        var buttons = Parse(Input);
        var seen = new HashSet<int> { 0 };
        var search = new Queue<int>();
        search.Enqueue(0);

        while (search.TryDequeue(out var currentValue))
            foreach (var button in buttons) {
                var value = button.Press(currentValue);

                if (value > 9999) continue;

                if (seen.Add(value))
                    search.Enqueue(value);
            }

        return seen.Sum();
    }

    private const string? ExampleInput =
        """
        [9] [*9] [/2] [1->9] [oct] [bksp]
        """;

    [Fact]
    public void ParseCreatesCorrectButtons() {
        var buttons = Parse(ExampleInput!);
        Assert.Equal(6, buttons.Length);

        Assert.IsType<AppendButton>(buttons[0]);
        Assert.Equal(9, ((AppendButton)buttons[0]).Appender);

        Assert.IsType<MultiplyButton>(buttons[1]);
        Assert.Equal(9, ((MultiplyButton)buttons[1]).Multiplier);

        Assert.IsType<DivideButton>(buttons[2]);
        Assert.Equal(2, ((DivideButton)buttons[2]).Divisor);

        Assert.IsType<ReplaceButton>(buttons[3]);
        Assert.Equal(1, ((ReplaceButton)buttons[3]).Before);
        Assert.Equal(9, ((ReplaceButton)buttons[3]).After);

        Assert.IsType<OctalButton>(buttons[4]);
        Assert.IsType<BackspaceButton>(buttons[5]);
    }

    [Fact]
    public void SolvesPartOneExample() {
        var actual = new Day5(ExampleInput, Output).SolvePartOne();
        Assert.Equal(4268, actual);
    }

    [Fact]
    public void SolvesPartTwoExample() {
        var actual = new Day5(ExampleInput, Output).SolvePartTwo();
        Assert.Equal(35332647, actual);
    }

    [Fact]
    public void AppendButtonWorks() {
        var append3 = new AppendButton(3);
        Assert.Equal(3, append3.Press(0));
        Assert.Equal(33, append3.Press(3));
    }

    [Fact]
    public void MultiplyButtonWorks() {
        var mul11 = new MultiplyButton(11);
        Assert.Equal(0, mul11.Press(0));
        Assert.Equal(1353, mul11.Press(123));
    }

    [Fact]
    public void DivideButtonWorks() {
        var div7 = new DivideButton(7);
        Assert.Equal(16, div7.Press(118));
        Assert.Equal(2, div7.Press(16));
    }

    [Fact]
    public void ReplaceButtonWorks() {
        var repl18 = new ReplaceButton(1, 8);
        Assert.Equal(808, repl18.Press(101));

        var repl08 = new ReplaceButton(0, 8);
        Assert.Equal(8, repl08.Press(0));
    }

    [Fact]
    public void OctalButtonWorks() {
        var oct = new OctalButton();
        Assert.Equal(173, oct.Press(123));
        Assert.Equal(255, oct.Press(173));
    }

    [Fact]
    public void BackspaceButtonWorks() {
        var back = new BackspaceButton();
        Assert.Equal(2, back.Press(26));
        Assert.Equal(0, back.Press(2));
        Assert.Equal(0, back.Press(0));
    }

    private interface IButton {
        int Press(int currentValue);
    }

    private class AppendButton(int number) : IButton {
        public int Press(int currentValue) => currentValue * 10 + number;

        public int Appender => number;
    }

    private class MultiplyButton(int number) : IButton {
        public int Press(int currentValue) => currentValue * number;

        public int Multiplier => number;
    }

    private class DivideButton(int number) : IButton {
        public int Press(int currentValue) => currentValue / number;

        public int Divisor => number;
    }

    private class ReplaceButton(int before, int after) : IButton {
        public int Press(int currentValue) =>
            int.Parse(currentValue.ToString().Replace((char)('0' + before), (char)('0' + after)));

        public int Before => before;

        public int After => after;
    }

    private class OctalButton : IButton {
        public int Press(int currentValue) => int.Parse(Convert.ToString(currentValue, 8));
    }

    private class BackspaceButton : IButton {
        public int Press(int currentValue) => currentValue / 10;
    }
}