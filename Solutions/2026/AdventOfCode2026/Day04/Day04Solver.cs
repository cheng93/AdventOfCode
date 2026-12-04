using System.Text.RegularExpressions;

namespace AdventOfCode2026.Day04;

public static class Day04Solver
{
    public static int PuzzleOne(string input) =>
        input
            .Split(Environment.NewLine)
            .Sum(Solve);

    public static int PuzzleTwo(string input) =>
        Solve(input.Replace(Environment.NewLine, string.Empty));

    private static int Solve(string barcode)
    {
        for (var i = 1; i <= barcode.Length; i++)
        {
            var candidates = new Dictionary<int, HashSet<char>>();
            var invalid = false;
            for (var j = 0; j < barcode.Length; j++)
            {
                var key = j % i;
                candidates.TryAdd(key, new HashSet<char>());
                var set = candidates[key];
                var colour = barcode[j];
                if (colour != '?')
                {
                    set.Add(colour);
                }

                if (set.Count > 1)
                {
                    invalid = true;
                }
            }

            if (invalid)
            {
                continue;
            }

            return i;
        }

        throw new Exception();
    }
}