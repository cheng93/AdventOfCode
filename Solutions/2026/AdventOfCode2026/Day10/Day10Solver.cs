using System.Globalization;
using System.Numerics;

namespace AdventOfCode2026.Day10;

public static class Day10Solver
{
    public static long PuzzleOne(string input)
    {
        var parts = input.Split($"{Environment.NewLine}{Environment.NewLine}");

        var product = 1L;
        foreach (var part in parts)
        {
            var lines = part.Split(Environment.NewLine);
            var region = new Dictionary<Complex, char>();
            var robots = new List<Complex>();
            var shelters = new List<Complex>();

            for (var j = 0; j < lines.Length; j++)
            {
                var line = lines[j];
                for (var i = 0; i < line.Length; i++)
                {
                    var point = new Complex(i, j);
                    region.Add(point, line[i]);
                    if (line[i] == '@')
                    {
                        robots.Add(point);
                    }

                    if (line[i] == 'S')
                    {
                        shelters.Add(point);
                    }
                }
            }

            product *= robots.Sum(Move);

            int Move(Complex robot)
            {
                var queue = new Queue<(Complex Point, int Length)>();
                queue.Enqueue((robot, 0));
                var seen = new HashSet<Complex> { robot };

                while (queue.Any())
                {
                    var (point, length) = queue.Dequeue();

                    var dir = new Complex[]
                    {
                        new(1, 0),
                        new(0, 1),
                        new(-1, 0),
                        new(0, -1)
                    };
                    var neighbours = dir
                        .Select(d => d + point)
                        .Where(n => region.TryGetValue(n, out var k)
                            && k is '.' or 'S');

                    foreach (var neighbour in neighbours)
                    {
                        if (seen.Add(neighbour))
                        {
                            if (shelters.Contains(neighbour))
                            {
                                return length + 1;
                            }
                            queue.Enqueue((neighbour, length + 1));
                        }
                    }
                }

                throw new Exception();
            }
        }

        return product;
    }

    public static long PuzzleTwo(string input)
    {
        var parts = input.Split($"{Environment.NewLine}{Environment.NewLine}");

        var product = 1L;
        foreach (var part in parts)
        {
            var lines = part.Split(Environment.NewLine);
            var region = new Dictionary<Complex, char>();
            var robotOrigins = new List<Complex>();
            var shelters = new List<Complex>();
            var cacheMove = new Dictionary<Complex, int>();

            for (var j = 0; j < lines.Length; j++)
            {
                var line = lines[j];
                for (var i = 0; i < line.Length; i++)
                {
                    var point = new Complex(i, j);
                    region.Add(point, line[i]);
                    if (line[i] == '@')
                    {
                        robotOrigins.Add(point);
                    }

                    if (line[i] == 'S')
                    {
                        shelters.Add(point);
                    }
                }
            }

            product *= MoveAll();
            int MoveAll()
            {
                string Key(IEnumerable<Complex> r) => string.Join('|', r);

                Complex[] Unkey(string s) => s
                    .Split('|')
                    .Select(x => Complex.Parse(x, CultureInfo.InvariantCulture))
                    .ToArray();

                var queue = new PriorityQueue<string, int>();
                queue.Enqueue(Key(robotOrigins), Guess(robotOrigins));
                var scores = new Dictionary<string, int> { { Key(robotOrigins), 0 } };

                while (queue.Count > 0)
                {
                    queue.TryPeek(out _, out var length);
                    var key = queue.Dequeue();
                    var robots = Unkey(key);
                    if (shelters.All(s => robots.Contains(s)))
                    {
                        return length;
                    }

                    var dir = new Complex[]
                    {
                        new(1, 0),
                        new(0, 1),
                        new(-1, 0),
                        new(0, -1)
                    };
                    var neighbours = dir
                        .Select(d =>
                            robots
                                .Select(r =>
                                {
                                    var n = r + d;
                                    return region[n] is not '#' ? n : r;
                                })
                                .ToArray());

                    foreach (var neighbour in neighbours)
                    {
                        var newScore = scores[key] + 1;
                        var newKey = Key(neighbour);
                        if (!scores.TryGetValue(newKey, out var newKeyScore) || newScore < newKeyScore)
                        {
                            scores[newKey] = newScore;
                            queue.Enqueue(newKey, newScore + Guess(neighbour));
                        }
                    }
                }

                throw new Exception();

                int Guess(IEnumerable<Complex> robots)
                {
                    return robots.Select(Move).Max();
                }
            }

            int Move(Complex robot)
            {
                if (shelters.Contains(robot))
                {
                    return 0;
                }

                if (cacheMove.TryGetValue(robot, out var cached))
                {
                    return cached;
                }
                var queue = new Queue<(Complex Point, int Length)>();
                queue.Enqueue((robot, 0));
                var seen = new HashSet<Complex> { robot };

                while (queue.Any())
                {
                    var (point, length) = queue.Dequeue();

                    var dir = new Complex[]
                    {
                        new(1, 0),
                        new(0, 1),
                        new(-1, 0),
                        new(0, -1)
                    };
                    var neighbours = dir
                        .Select(d => d + point)
                        .Where(n => region.TryGetValue(n, out var k)
                                    && k is not '#');

                    foreach (var neighbour in neighbours)
                    {
                        if (seen.Add(neighbour))
                        {
                            if (shelters.Contains(neighbour))
                            {
                                cacheMove.Add(robot, length + 1);
                                return length + 1;
                            }
                            queue.Enqueue((neighbour, length + 1));
                        }
                    }
                }

                throw new Exception();
            }
        }

        return product;
    }
}