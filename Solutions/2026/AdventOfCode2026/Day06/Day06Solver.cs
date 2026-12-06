namespace AdventOfCode2026.Day06;

using Coord = (int X, int Y);

public static class Day06Solver
{
    public static long PuzzleOne(string input)
    {
        var connections = input
            .Split(Environment.NewLine)
            .Select(x => x.Split('-'))
            .ToDictionary(
                x => int.Parse(x[0]),
                x => x[1].Split(',').Select(int.Parse));

        var lights = new Dictionary<int, HashSet<int>>();

        foreach (var connection in connections)
        {
            lights.TryAdd(connection.Key, []);
            foreach (var connected in connection.Value)
            {
                lights.TryAdd(connected, []);
                lights[connection.Key].Add(connected);
                lights[connected].Add(connection.Key);
            }
        }

        var corners = lights.Where(l => l.Value.Count == 2).Select(l => l.Key);
        var queue = new Queue<int>(corners);
        var seen = new HashSet<int>(queue);

        while (queue.Any())
        {
            var current = queue.Dequeue();
            if (!queue.Any())
            {
                return current;
            }

            foreach (var neighbour in lights[current])
            {
                if (seen.Add(neighbour))
                {
                    queue.Enqueue(neighbour);
                }
            }
        }

        throw new Exception();
    }

    public static string PuzzleTwo(string input, int find = 2026, Coord[]? coords = null)
    {
        coords ??= [(47, 30), (29, 59), (56, 35)];
        var connections = input
            .Split(Environment.NewLine)
            .Select(x => x.Split('-'))
            .ToDictionary(
                x => int.Parse(x[0]),
                x => x[1].Split(',').Select(int.Parse));

        var lights = new Dictionary<int, HashSet<int>>();

        foreach (var connection in connections)
        {
            lights.TryAdd(connection.Key, []);
            foreach (var connected in connection.Value)
            {
                lights.TryAdd(connected, []);
                lights[connection.Key].Add(connected);
                lights[connected].Add(connection.Key);
            }
        }

        var prev = new Dictionary<int, int>();
        var corners = lights
            .Where(l => l.Value.Count == 2)
            .Select(l => l.Key)
            .ToArray();
        var queue = new Queue<int>(corners.Take(1));
        var seen = new HashSet<int>(queue);

        var end = 0;
        while (queue.Any())
        {
            var current = queue.Dequeue();
            if (corners.Skip(1).Contains(current))
            {
                end = current;
                break;
            }

            foreach (var neighbour in lights[current])
            {
                if (seen.Add(neighbour))
                {
                    prev[neighbour] = current;
                    queue.Enqueue(neighbour);
                }
            }
        }

        var positions = new Dictionary<int, Coord>();
        queue = new();
        queue.Enqueue(end);
        seen = new(queue);
        var y = 0;
        while (queue.Any())
        {
            var x = 0;
            var current = queue.Dequeue();
            var currentX = current;
            if (y == 0)
            {
                do
                {
                    positions[currentX] = (x, y);
                    seen.Add(currentX);
                    x++;
                } while (prev.TryGetValue(currentX, out currentX));
            }
            else
            {
                while (currentX != 0)
                {
                    positions[currentX] = (x, y);
                    seen.Add(currentX);
                    x++;
                    currentX = lights[currentX]
                        .FirstOrDefault(l => !seen.Contains(l) && lights[l].Intersect(seen).Count() == 2);
                }
            }

            var next = lights[current].FirstOrDefault(l => !seen.Contains(l));
            if (next != 0)
            {
                queue.Enqueue(next);
            }

            y++;
        }

        Coord Clockwise(Coord p) => (p.Y, p.X * -1);
        Coord ReflectX(Coord p) => (p.X * -1, p.Y);
        Coord ReflectY(Coord p) => (p.X, p.Y * -1);

        var transformations = new[]
        {
            (Coord p) => p,
            p => Clockwise(p),
            p => Clockwise(Clockwise(p)),
            p => Clockwise(Clockwise(Clockwise(p))),
            p => ReflectX(p),
            p => ReflectY(p),
            p => ReflectX(Clockwise(p)),
            p => ReflectY(Clockwise(p))
        };

        foreach (var transformation in transformations)
        {
            var one = transformation(positions[1]);
            var translateBy = (coords[0].X - one.X, coords[0].Y - one.Y);
            Coord Translate(Coord p, Coord by) => (p.X + by.X, p.Y + by.Y);
            Coord Transform(Coord p) => Translate(transformation(p), translateBy);
            var two = Transform(positions[2]);
            var three = Transform(positions[3]);

            if (coords[1] == two && coords[2] == three)
            {
                var found = Transform(positions[find]);
                return $"{found.X},{found.Y}";
            }
        }

        throw new Exception();
    }
}