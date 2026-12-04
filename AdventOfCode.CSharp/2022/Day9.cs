using AdventOfCode.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AdventOfCode.CSharp._2022;

public class Day9(string? input = null, ITestOutputHelper? outputHelper = null)
    : Solver(input, outputHelper) {
    private readonly HashSet<Tuple<int, int>> tailHistory = [];

    private class IntPoint {
        public int X { get; set; }

        public int Y { get; set; }

        public Tuple<int, int> AsTuple() => Tuple.Create(X, Y);
    }

    protected override long SolvePartOne() {
        var h = new IntPoint();
        var t = new IntPoint();

        RememberTheTail(t);

        foreach (var instruction in Input.Lines()) {
            var direction = instruction[0];
            var steps = int.Parse(instruction.Substring(1).Trim());

            for (var i = 0; i < steps; ++i) {
                // take head step
                switch (direction) {
                    case 'U': h.Y++; break;
                    case 'D': h.Y--; break;
                    case 'L': h.X--; break;
                    case 'R': h.X++; break;
                }

                // take tail step
                var z = Math.Max(Math.Abs(h.X - t.X), Math.Abs(h.Y - t.Y)) > 1 ? 0 : 1;
                if (h.X - t.X > z) t.X++;
                if (h.Y - t.Y > z) t.Y++;
                if (t.X - h.X > z) t.X--;
                if (t.Y - h.Y > z) t.Y--;

                // TODO: retroscope - DrawMap(h, t, direction, steps, i);
                RememberTheTail(t);
            }
        }

        DrawMap(h, t);

        return tailHistory.Distinct().Count();
    }
    
    protected override long SolvePartTwo() {
        var rope = Enumerable.Range(0, 10).Select(_ => new IntPoint()).ToArray();

        RememberTheTail(rope[9]);

        foreach (var instruction in Input.Lines()) {
            var direction = instruction[0];
            var steps = int.Parse(instruction.Substring(1).Trim());

            for (var i = 0; i < steps; ++i) {
                // take head step
                switch (direction) {
                    case 'U': rope[0].Y++; break;
                    case 'D': rope[0].Y--; break;
                    case 'L': rope[0].X--; break;
                    case 'R': rope[0].X++; break;
                }

                for (var k = 0; k < 9; k++) {
                    // take tail step
                    var h = rope[k];
                    var t = rope[k + 1];
                    var z = Math.Max(Math.Abs(h.X - t.X), Math.Abs(h.Y - t.Y)) > 1 ? 0 : 1;
                    if (h.X - t.X > z) rope[k + 1].X++;
                    if (h.Y - t.Y > z) rope[k + 1].Y++;
                    if (t.X - h.X > z) rope[k + 1].X--;
                    if (t.Y - h.Y > z) rope[k + 1].Y--;
                }

                RememberTheTail(rope[9]);
            }
        }

        DrawMap(rope[0], rope[9]);

        return tailHistory.Distinct().Count();
    }

    private void RememberTheTail(IntPoint t) {
        tailHistory.Add(t.AsTuple());
    }

    private void DrawMap(IntPoint h, IntPoint t) {
        var minX = tailHistory.Min(p => p.Item1);
        var maxX = tailHistory.Max(p => p.Item1);
        var minY = tailHistory.Min(p => p.Item2);
        var maxY = tailHistory.Max(p => p.Item2);

        var buffer = new char[maxX - minX + 1];

        for (var y = maxY; y >= minY; y--) {
            var i = 0;
            for (var x = minX; x <= maxX; x++) {
                buffer[i++] =
                    h.X == x && h.Y == y ? 'H' :
                    t.X == x && t.Y == y ? 'T' :
                    tailHistory.First().Equals(Tuple.Create(x, y)) ? 's' :
                    tailHistory.Contains(Tuple.Create(x, y)) ? '#' : '.';
            }

            Trace.WriteLine(new string(buffer));
        }

        Trace.WriteLine();
    }

    private const string? ExampleInput = @"
R 4
U 4
L 3
D 1
R 4
D 1
L 5
R 2
";

    private const string ExampleInput2 = @"
R 5
U 8
L 8
D 3
R 17
D 10
L 25
U 20
";

    [Fact]
    public void SolvesPartOneExample() {
        var actual = new Day9(ExampleInput, Output).SolvePartOne();
        Assert.Equal(13, actual);
    }

    [Fact]
    public void SolvesPartTwoExample1() {
        var actual = new Day9(ExampleInput, Output).SolvePartTwo();
        Assert.Equal(1, actual);
    }

    [Fact]
    public void SolvesPartTwoExample2() {
        var actual = new Day9(ExampleInput2, Output).SolvePartTwo();
        Assert.Equal(36, actual);
    }
}