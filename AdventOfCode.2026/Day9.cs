using System.Text;
using AdventOfCode.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AdventOfCode._2026;

public class Day9(string? input = null, ITestOutputHelper? outputHelper = null)
    : Solver(input, outputHelper) {
    [Flags]
    private enum Connections : ushort {
        None = 0,

        Up = 1,

        Right = 2,

        Down = 4,

        Left = 8,

        Indeterminate = 16
    };

    private static char[,] Parse(string input) {
        var lines = input.Lines();
        var h = lines.Length;
        var w = lines[0].Length;

        var board = new char[h, w];
        for (var y = 0; y < h; ++y)
        for (var x = 0; x < w; ++x)
            board[y, x] = lines[y][x];

        return board;
    }

    private static string Render(char[,] board) {
        var h = board.GetLength(0);
        var w = board.GetLength(1);

        var sb = new StringBuilder(h * (w + 1));
        for (var y = 0; y < h; ++y) {
            for (var x = 0; x < w; ++x)
                sb.Append(board[y, x]);

            sb.Append('\n');
        }

        return sb.ToString();
    }

    private static long Score(char[,] board) {
        var h = board.GetLength(0);
        var w = board.GetLength(1);

        var score = 0L;

        for (var y = 0; y < h; ++y)
        for (var x = 0; x < w; ++x)
            score += board[y, x] switch {
                '|' => 2,
                '-' => 3,
                'F' => 5,
                '7' => 7,
                'L' => 11,
                'J' => 13,
                _ => 0
            } * (1 + y + 1000 * x);

        return score;
    }

    protected override long SolvePartOne() {
        var board = Parse(Input);
        var h = board.GetLength(0);
        var w = board.GetLength(1);

        // initialise the connections array and the open set of points to consider 
        var options = new Connections[h, w];
        var open = new HashSet<(int x, int y)>();
        for (var y = 0; y < h; ++y) {
            for (var x = 0; x < w; ++x) {
                options[y, x] = board[y, x] switch {
                    '#' => Connections.None,
                    '|' => Connections.Up | Connections.Down,
                    '-' => Connections.Left | Connections.Right,
                    'F' => Connections.Down | Connections.Right,
                    '7' => Connections.Down | Connections.Left,
                    'L' => Connections.Up | Connections.Right,
                    'J' => Connections.Up | Connections.Left,
                    '.' => Connections.Indeterminate,
                    _ => throw new ArgumentOutOfRangeException()
                };

                if (board[y, x] == '.')
                    open.Add((x, y));
            }
        }

        // now iteratively deduce connections
        var next = new HashSet<(int x, int y)>();
        while (true) {
            foreach (var point in open) {
                // consider firm connections first
                var connectUp = point.y > 0 && options[point.y - 1, point.x].HasFlag(Connections.Down);
                var connectRight = point.x < w - 1 && options[point.y, point.x + 1].HasFlag(Connections.Left);
                var connectDown = point.y < h - 1 && options[point.y + 1, point.x].HasFlag(Connections.Up);
                var connectLeft = point.x > 0 && options[point.y, point.x - 1].HasFlag(Connections.Right);

                var connections =
                    (connectUp ? 1 : 0)
                    + (connectRight ? 1 : 0)
                    + (connectDown ? 1 : 0)
                    + (connectLeft ? 1 : 0);

                // if we are not firmly connected, look for potential connections
                if (connections != 2) {
                    connectUp = connectUp || point.y > 0 && options[point.y - 1, point.x].HasFlag(Connections.Indeterminate);
                    connectRight = connectRight || point.x < w - 1 && options[point.y, point.x + 1].HasFlag(Connections.Indeterminate);
                    connectDown = connectDown || point.y < h - 1 && options[point.y + 1, point.x].HasFlag(Connections.Indeterminate);
                    connectLeft = connectLeft || point.x > 0 && options[point.y, point.x - 1].HasFlag(Connections.Indeterminate);

                    connections =
                        (connectUp ? 1 : 0)
                        + (connectRight ? 1 : 0)
                        + (connectDown ? 1 : 0)
                        + (connectLeft ? 1 : 0);
                }

                // if we don't have exactly two, skip
                if (connections != 2) {
                    next.Add(point);
                    continue;
                }

                // pick the shape matching the connections
                var trace =
                    connectUp && connectDown ? '|' :
                    connectLeft && connectRight ? '-' :
                    connectDown && connectRight ? 'F' :
                    connectDown && connectLeft ? '7' :
                    connectUp && connectRight ? 'L' :
                    connectUp && connectLeft ? 'J' :
                    throw new InvalidOperationException();

                // update the memory
                board[point.y, point.x] = trace;
                options[point.y, point.x] =
                    (connectUp ? Connections.Up : 0) |
                    (connectRight ? Connections.Right : 0) |
                    (connectDown ? Connections.Down : 0) |
                    (connectLeft ? Connections.Left : 0);
            }

            if (open.Count == next.Count)
                break;

            open = [.. next];
            next.Clear();
        }

        Trace.WriteLine(Render(board));
        return Score(board);
    }

    protected override long SolvePartTwo() => throw new NotImplementedException("Solve part 1 first");

    private const string? ExampleInput =
        """
        ...#..
        ......
        F...F.
        L..7..
        ......
        ...#..
        """;

    private const string? ExampleLargeInput =
        """
        ..........
        .|.F..|...
        ..|....-..
        ...L.F-..J
        L...#...-.
        .....-...|
        ..7#L..|..
        |.........
        ..||..-.-.
        ..........
        """;

    private const string ExampleTinySolution =
        """
        F-7
        |#|
        L-J
        """;

    private const string ExampleSolution =
        """
        F-7#F7
        L.....
        F..JF.
        L..7..
        F.....
        L-J#LJ
        """;

    private const string ExampleLargeSolution =
        """
        F7F-.....7
        |||F..|L..
        ..||FJL-..
        ...LJF-..J
        L..7#L..-7
        F..JF-.F7|
        |F7#L..|||
        |||F...JLJ
        ||||..---7
        LJLJL----J
        """;

    [Theory]
    [InlineData(ExampleTinySolution, 50104)]
    [InlineData(ExampleSolution, 290521)]
    [InlineData(ExampleLargeSolution, 1853455)]
    public void ScoresExampleSolutionsCorrectly(string board, int expected) {
        var actual = Score(Parse(board));
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(ExampleInput, 290521)]
    [InlineData(ExampleLargeInput, 1853455)]
    public void SolvesPartOneExamples(string input, long expected) {
        var actual = new Day9(input, Output).SolvePartOne();
        Assert.Equal(expected, actual);
    }
}