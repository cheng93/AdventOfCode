namespace AdventOfCode2026.Day09.Tests;

public class Day09SolverTests
{
    public static TheoryData<int, string> PuzzleOneTestData
        = new()
        {
            {
                290521,
                """
                ...#..
                ......
                F...F.
                L..7..
                ......
                ...#..
                """
            },
            {
                50104,
                """
                F-7
                |#|
                L-J
                """
            },
            {
                1853455,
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
                """
            },
        };

    [Theory]
    [MemberData(nameof(PuzzleOneTestData))]
    public void PuzzleOne(int expected, string input)
    {
        var actual = Day09Solver.PuzzleOne(input);

        Assert.Equal(expected, actual);
    }

    public static TheoryData<int, string> PuzzleTwoTestData
        = new()
        {
            {
                662985,
                """
                ...#..
                ......
                F...F.
                L..7..
                ......
                ...#..
                """
            },
            {
                2663193,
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
                """
            },
        };

    [Theory]
    [MemberData(nameof(PuzzleTwoTestData))]
    public void PuzzleTwo(int expected, string input)
    {
        var actual = Day09Solver.PuzzleTwo(input);

        Assert.Equal(expected, actual);
    }
}