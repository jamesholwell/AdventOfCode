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
    
    private long Solve(string input) {
        var position = 0;
        var distance = 0;

        foreach (var instruction in Parse(input)) {
            if (position >= instruction)
                distance += 6 - position + instruction;
            else
                distance += instruction - position;

            position = instruction;
        }

        return distance;
    }

    private static int Wrap(int i, int m) => (i % m + m) % m;
    
    private string Rearrange(string s) {
        var parsed = Parse(s);
        
        // build the stock
        var stock = new int[6];
        foreach (var c in parsed)
            stock[c]++;

        // set up the output
        var output = new int[s.Length];
        var idx = -1;
        
        // start at red and look for longest path to next node
        var position = 0;
        while (++idx < parsed.Length) {
            var np = -1;
            for (var i = 0; i < 6; i++) {
                np = Wrap(position - i, 6);
                if (stock[np] > 0) 
                    break;
            }

            stock[np]--;
            output[idx] = np;
            position = output[idx];
        }
        
        var outputString = new string(output.Select(o => o switch {
            0 => 'r',
            1 => 'o',
            2 => 'y',
            3 => 'g',
            4 => 'b',
            5 => 'v',
            _ => throw new ArgumentOutOfRangeException()
        }).ToArray());

        Trace.WriteLine("Input:");
        Trace.WriteLine(s);
        Trace.WriteLine();
        Trace.WriteLine("Rearranged:");
        Trace.WriteLine(outputString);
        
        return outputString;
    }

    protected override long SolvePartOne() => Solve(Input);
    

    protected override long SolvePartTwo() => Solve(Rearrange(Input));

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