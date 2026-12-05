using AdventOfCode2026.Day05;

namespace AdventOfCode2026.Tests.Day05;

public class Day05SolverTests
{
    public static TheoryData<int, string> PuzzleOneTestData
        = new()
        {
            {
                4268,
                """
                [9] [*9] [/2] [1->9] [oct] [bksp]
                """
            },
        };

    [Theory]
    [MemberData(nameof(PuzzleOneTestData))]
    public void PuzzleOne(int expected, string input)
    {
        var actual = Day05Solver.PuzzleOne(input);

        Assert.Equal(expected, actual);
    }

    public static TheoryData<int, string> PuzzleTwoTestData
        = new()
        {
            {
                35332647,
                """
                [9] [*9] [/2] [1->9] [oct] [bksp]
                """
            },
        };

    [Theory]
    [MemberData(nameof(PuzzleTwoTestData))]
    public void PuzzleTwo(int expected, string input)
    {
        var actual = Day05Solver.PuzzleTwo(input);

        Assert.Equal(expected, actual);
    }
}