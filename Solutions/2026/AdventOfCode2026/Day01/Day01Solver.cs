namespace AdventOfCode2026.Day01;

public static class Day01Solver
{
    public static long PuzzleOne(string input) =>
        input
            .Split(Environment.NewLine)
            .CountBy(long.Parse)
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Aggregate(1L, (agg, cur) => agg * cur.Key);

    public static long PuzzleTwo(string input) =>
        input
            .Split(Environment.NewLine)
            .CountBy(long.Parse)
            .OrderBy(x => x.Value)
            .Take(3)
            .Aggregate(1L, (agg, cur) => agg * cur.Key);
}