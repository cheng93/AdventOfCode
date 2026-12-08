using MathNet.Numerics;

namespace AdventOfCode2026.Day08;

public static class Day08Solver
{
    public static string PuzzleOne(string input) => Solve(input, 0);

    public static string PuzzleTwo(string input) => Solve(input, 100000000000000L);

    private static string Solve(string input, long add)
    {
        var parts = input
            .Split(Environment.NewLine)
            .Select(x => x.Split(' ')[^1])
            .ToArray();

        var seed = parts[0];
        var start = int.Parse(parts[1]) + add;
        var length = int.Parse(parts[2]);

        var str = string.Empty;

        for (var i = 0; i < length; i++)
        {
            str += Find(start + i);
        }

        return str;

        char Find(long index)
        {
            if (index <= seed.Length)
            {
                return seed[(int)index - 1];
            }

            var indexMinusSeed = index - seed.Length;
            var roots = FindRoots.Quadratic(indexMinusSeed * - 2, 1, 1);
            var n = (long)Math.Ceiling(Math.Max(roots.Item1.Real, roots.Item2.Real));
            var sum = n * (n + 1) / 2;
            var offset = sum - indexMinusSeed;

            var found = Find(n + offset);
            return found;
        }
    }
}