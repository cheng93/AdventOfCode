namespace AdventOfCode2026.Day05;

public static class Day05Solver
{
    public static int PuzzleOne(string input) => Solve(input, 3);
    public static long PuzzleTwo(string input) => Solve(input, null);

    private static int Solve(string input, int? maxDepth)
    {
        Func<string, string> Append(string a) => x => x == "0" ? a : x + a;
        Func<string, string> Multiply(string a) => x => (int.Parse(x) * int.Parse(a)).ToString();
        Func<string, string> Divide(string a) => x => (int.Parse(x) / int.Parse(a)).ToString();
        Func<string, string> Replace(char a, char b) => x => x.Replace(a, b);
        Func<string, string> Octal() => x => Convert.ToString(int.Parse(x), 8);
        Func<string, string> Delete() => x => (int.Parse(x) / 10).ToString();

        var buttons = input
            .Split(" ")
            .Select(x => x.Trim('[', ']') switch
            {
                { } s when s.Contains('*') => Multiply(s[1..]),
                { } s when s.Contains('/') => Divide(s[1..]),
                { } s when s.Contains("->") => Replace(s[0], s[^1]),
                "oct" => Octal(),
                "bksp" => Delete(),
                { } s => Append(s)
            })
            .ToArray();

        var set = new HashSet<string> { "0" };
        var queue = new Queue<(string Number, int Depth)>();
        queue.Enqueue(("0", 0));

        while (queue.Any())
        {
            var (current, depth) = queue.Dequeue();

            foreach (var button in buttons)
            {
                var next = button(current);
                if (next.Length > 4)
                {
                    continue;
                }
                if (set.Add(next) && (!maxDepth.HasValue || depth < maxDepth - 1))
                {
                    queue.Enqueue((next, depth + 1));
                }
            }
        }

        return set.Select(int.Parse).Sum();
    }
}