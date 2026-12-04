namespace AdventOfCode2026.Day04.Tests;

public class Day04SolverTests
{
    public static TheoryData<int, string> PuzzleOneTestData
        = new()
        {
            {
                16,
                """
                rgbrgbrgbr
                ?rv
                o??v???y
                ??bg?v??
                ??b?????
                ???
                """
            },
        };

    [Theory]
    [MemberData(nameof(PuzzleOneTestData))]
    public void PuzzleOne(int expected, string input)
    {
        var actual = Day04Solver.PuzzleOne(input);

        Assert.Equal(expected, actual);
    }

    public static TheoryData<int, string> PuzzleTwoTestData
        = new()
        {
            {
                16,
                """
                rro??
                ?g
                ?g???
                ??r?????
                ??g?
                ??
                yy?v?o
                ???v
                b?g??
                ?y??v?or
                ????r?o
                ??
                ?????
                ?r??v?r
                """
            },
        };

    [Theory]
    [MemberData(nameof(PuzzleTwoTestData))]
    public void PuzzleTwo(int expected, string input)
    {
        var actual = Day04Solver.PuzzleTwo(input);

        Assert.Equal(expected, actual);
    }
}