namespace AdventOfCode2026.Day03;

using Tree = (int X, int Y);

public static class Day03Solver
{
    public static long PuzzleOne(string input) => Solve(input, false);

    public static long PuzzleTwo(string input) => Solve(input, true);

    private static long Solve(string input, bool rotate)
    {
        var lines = input.Split(Environment.NewLine);
        var trees = new HashSet<Tree>();
        int maxY = int.MinValue;

        for (var y = 0; y < lines.Length; y++)
        {
            maxY = Math.Max(maxY, y);
            var line = lines[y];
            for (var x = 0; x < line.Length; x++)
            {
                if (line[x] == '#')
                {
                    trees.Add((x, y));
                }
            }
        }

        var squares = 0;

        foreach (var tree in trees)
        {
            var maxLength = rotate ? maxY : Math.Min(maxY - tree.X, maxY - tree.Y);
            for (var i = 1; i <= maxLength; i++)
            {
                var rotations = rotate
                    ? Rotations(tree, i)
                    : Rotations(tree, i).Take(1);
                foreach (var rotated in rotations)
                {
                    if (rotated.All(trees.Contains))
                    {
                        squares++;
                    }
                }
            }
        }

        return squares;
    }

    private static IEnumerable<Tree[]> Rotations(Tree tree, int maxLength)
    {
        var translations = new Func<Tree, Tree>[]
        {
            x => x,
            x => (x.X + x.Y * -1, x.Y + x.X),
            x => (x.Y * -1, x.X),
        };
        for (var i = 0; i < maxLength; i++)
        {
            yield return translations
                .Select(t => t((maxLength - i, i)))
                .Select(t => (tree.X + t.X, tree.Y + t.Y))
                .ToArray();
        }
    }
}