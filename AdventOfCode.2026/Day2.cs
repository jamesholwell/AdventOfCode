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

    protected override long SolvePartTwo() {
        // build stock of each colour
        int r = 0, o = 0, y = 0, g = 0, b = 0, v = 0;
        foreach (var c in Input)
            switch (c) {
                case 'r': r++; break;
                case 'o': o++; break;
                case 'y': y++; break;
                case 'g': g++; break;
                case 'b': b++; break;
                case 'v': v++; break;
            }

        // let a be the steps advanced so far, and s be the number of steps to the next colour. start at red.
        var a = 6 * r;
        var s = 5;

        if (v > 0) // if we have some violet we advance to it (s = 5 steps) and then repeat
            a += s + 6 * (v - 1);
        else
            s--; // otherwise we had 1 fewer steps than expected to travel to the next colour

        // next furthest away is blue
        if (b > 0) {
            a += s + 6 * (b - 1);
            s = 5;
        }
        else
            s--;

        // then green
        if (g > 0) {
            a += s + 6 * (g - 1);
            s = 5;
        }
        else
            s--;

        // then yellow
        if (y > 0) {
            a += s + 6 * (y - 1);
            s = 5;
        }
        else
            s--;

        // and finally orange
        if (o > 0)
            a += s + 6 * (o - 1);

        return a;
    }

    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void SolvesPartOneExample(string input, int expected) {
        var actual = new Day2(input, Output).SolvePartOne();
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void SolvesPartTwoExample(string input, int expected) {
        var actual = new Day2(input, Output).SolvePartTwo();
        Assert.Equal(expected, actual);
    }
}