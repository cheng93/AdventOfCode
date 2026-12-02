namespace AdventOfCode2026.Day02.Tests;

public class Day02SolverTests
{
    public static TheoryData<long, string> PuzzleOneTestData
        = new()
        {
            {
                16,
                "obbvb"
            },
            {
                11,
                "roygbv"
            },
            {
                30,
                "vbgyor"
            },
            {
                35,
                "vvvvvv"
            },
        };

    [Theory]
    [MemberData(nameof(PuzzleOneTestData))]
    public void PuzzleOne(long expected, string input)
    {
        var actual = Day02Solver.PuzzleOne(input);

        Assert.Equal(expected, actual);
    }

    public static TheoryData<long, string> PuzzleTwoTestData
        = new()
        {
            {
                32,
                "rybryb"
            },
            {
                33,
                "vrvbvg"
            },
            {
                55,
                "groovyyoyo"
            },
            {
                103,
                "roygbvroygbvroygbv"
            },
        };

    [Theory]
    [MemberData(nameof(PuzzleTwoTestData))]
    public void PuzzleTwo(long expected, string input)
    {
        var actual = Day02Solver.PuzzleTwo(input);

        Assert.Equal(expected, actual);
    }
}