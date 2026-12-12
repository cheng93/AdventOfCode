namespace AdventOfCode2026.Day11;

public static class Day11Solver
{
    public static long PuzzleOne(string input)
        => Solve(input, 2026)
            .First()
            .Key.Min!.Value;

    public static long PuzzleTwo(string input)
        => Solve(input)
            .Where(r => r.Key.Contains(2026))
            .Sum(r => r.Value);

     private static Dictionary<Day11Range, long> Solve(string input, long? locationId = null)
    {
        IEnumerable<Func<Day11Range, IEnumerable<Day11Range>>> software = input
            .Split(Environment.NewLine)
            .Select(x =>
            {
                var splits = x.Split(' ');
                Func<Day11Range, Day11Range> instruction = splits.Contains("+")
                    ? range => range + long.Parse(splits[4])
                    : range => long.Parse(splits[2]) - range;

                Func<Day11Range, IEnumerable<Day11Range>> conditional = splits switch
                {
                    var s when s.Contains("<") => range =>
                    {
                        return [.. Iterate()];

                        IEnumerable<Day11Range> Iterate()
                        {
                            var lo = range < long.Parse(splits.Last());
                            var hi = range >= long.Parse(splits.Last());
                            if (lo != null)
                            {
                                yield return instruction(lo);
                            }

                            if (hi != null)
                            {
                                yield return hi;
                            }
                        }
                    },
                    var s when s.Contains(">") => range =>
                    {
                        return [.. Iterate()];

                        IEnumerable<Day11Range> Iterate()
                        {
                            var lo = range <= long.Parse(splits.Last());
                            var hi = range > long.Parse(splits.Last());
                            if (lo != null)
                            {
                                yield return lo;
                            }

                            if (hi != null)
                            {
                                yield return instruction(hi);
                            }
                        }
                    },
                    _ => range => [instruction(range)]
                };
                return conditional;
            })
            .ToArray();

        var ranges = new Dictionary<Day11Range, long>() { { new(locationId, locationId), 1 }};
        foreach (var instruction in software)
        {
            var newRanges = new Dictionary<Day11Range, long>();
            foreach (var range in ranges.Keys)
            {
                var factor = ranges.GetValueOrDefault(range, 1);
                foreach (var newRange in instruction(range))
                {
                    newRanges.TryAdd(newRange, 0);
                    newRanges[newRange] += factor;
                }
            }

            ranges = newRanges;
        }

        return ranges;
    }
}