using AdventOfCode.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AdventOfCode._2026;

public class Day10(string? input = null, ITestOutputHelper? outputHelper = null)
    : Solver(input, outputHelper) {
    private static char[,] ParseMap(string input) {
        var lines = input.Lines();
        var h = lines.Length;
        var w = lines[0].Length;

        var map = new char[h, w];

        for (var y = 0; y < h; ++y)
        for (var x = 0; x < w; ++x)
            map[y, x] = lines[y][x];

        return map;
    }

    private static long Solve(char[,] map) {
        var h = map.GetLength(0);
        var w = map.GetLength(1);

        var robots = new List<(int x, int y)>();
        for (var y = 0; y < h; ++y)
        for (var x = 0; x < w; ++x)
            if (map[y, x] == '@')
                robots.Add((x, y));

        return robots.Select(SolveRobot).Sum();

        int SolveRobot((int x, int y) robot) {
            var seen = new HashSet<(int x, int y)> { robot };
            var q = new Queue<(int x, int y, int d)>();
            q.Enqueue((robot.x, robot.y, 0));

            while (q.TryDequeue(out var position)) {
                var options = new[] {
                    position with { y = position.y - 1, d = position.d + 1 },
                    position with { x = position.x + 1, d = position.d + 1 },
                    position with { y = position.y + 1, d = position.d + 1 },
                    position with { x = position.x - 1, d = position.d + 1 }
                };

                for (var i = 0; i < 4; ++i) {
                    var next = options[i];

                    if (map[next.y, next.x] == 'S')
                        return next.d;

                    if (map[next.y, next.x] == '.' && seen.Add((next.x, next.y)))
                        q.Enqueue(next);
                }
            }

            return -1;
        }
    }

    protected override long SolvePartOne() => Input.Chunks().Select(ParseMap).Select(Solve).Aggregate((l, r) => l * r);

    protected override long SolvePartTwo() => throw new NotImplementedException("Solve part 1 first");

    private const string? ExampleInput =
        """
        ###################
        #@#...#@....#@....#
        #.#.#.#.###.#.#####
        #...#.#.#.#.#.#...#
        #.#####.#.#.#.#.#.#
        #....S#...#S#...#S#
        ###################

        #########################
        #@..#.#@....#@..#.#@....#
        #.###.#.#####.#.#.#####.#
        #.....#.#...#.#.#.#.#...#
        #####.#.#.###.###.#.#.###
        #....S#....S#....S#....S#
        #########################

        #########################
        #@..#...#@....#.#@......#
        #.#.#.#.#.#####.#.#.#####
        #.#...#.#.#.....#.#.....#
        #.#######.#.###.#.#####.#
        #...#...#.#...#.#.#...#.#
        #.#.#.###.###.#.#.###.#.#
        #.#....S#.....#S#...#..S#
        #########################
        """;

    [Theory]
    [InlineData(0, 28)]
    [InlineData(1, 36)]
    [InlineData(2, 48)]
    public void SolvesIndividualPartOneExamples(int chunk, int expected) {
        var input = ExampleInput!.Chunks()[chunk];
        var actual = new Day10(input, Output).SolvePartOne();
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void SolvesPartOneExample() {
        var actual = new Day10(ExampleInput, Output).SolvePartOne();
        Assert.Equal(48384, actual);
    }
}