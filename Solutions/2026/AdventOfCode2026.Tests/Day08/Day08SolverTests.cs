namespace AdventOfCode2026.Day08.Tests;

public class Day08SolverTests
{
    public static TheoryData<string, string> PuzzleOneTestData
        = new()
        {
            {
                "dceacbed",
                """
                Seed: abcde
                Password start: 60
                Password length: 8
                """
            },
        };

    [Theory]
    [MemberData(nameof(PuzzleOneTestData))]
    public void PuzzleOne(string expected, string input)
    {
        var actual = Day08Solver.PuzzleOne(input);

        Assert.Equal(expected, actual);
    }

    public static TheoryData<string, string> PuzzleTwoTestData
        = new()
        {
            {
                "edebcaac",
                """
                Seed: abcde
                Password start: 60
                Password length: 8
                """
            },
        };

    [Theory]
    [MemberData(nameof(PuzzleTwoTestData))]
    public void PuzzleTwo(string expected, string input)
    {
        var actual = Day08Solver.PuzzleTwo(input);

        Assert.Equal(expected, actual);
    }
}