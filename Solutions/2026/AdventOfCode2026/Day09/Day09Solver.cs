using System.Numerics;

namespace AdventOfCode2026.Day09;

public static class Day09Solver
{
    public static long PuzzleOne(string input)
    {
        var lines = input.Split(Environment.NewLine);
        var mainGrid = new Dictionary<Complex, char>();
        
        for (var j = 0; j < lines.Length; j++)
        {
            var line = lines[j];
            for (var i = 0; i < line.Length; i++)
            {
                mainGrid.Add(new(i, j), line[i]);
            }
        }

        var add = new Complex[]
        {
            new(1, 0),
            new(0, 1),
            new(-1, 0),
            new(0, -1)
        };
        var validConnections = new char[][]
        {
            ['7', 'J', '-'],
            ['L', 'J', '|'],
            ['F', 'L', '-'],
            ['F', '7', '|'],
        };

        int damaged;
        do
        {
            damaged = mainGrid.Values.Count(x => x == '.');
            foreach (var (key, value) in mainGrid)
            {
                if (value != '.')
                {
                    continue;
                }

                var components = GetComponents(key, mainGrid).ToArray();

                mainGrid[key] = components.Length == 1 ? components[0] : '.';
            }

        } while (damaged != mainGrid.Values.Count(x => x == '.'));

        var sum = 0L;
        foreach (var (key, value) in mainGrid)
        {
            var time = value switch
            {
                '|' => 2,
                '-' => 3,
                'F' => 5,
                '7' => 7,
                'L' => 11,
                'J' => 13,
                _ => 0
            };

            sum += time * (1 + (long)key.Imaginary + (long)key.Real * 1000);;
        }

        return sum;

        IEnumerable<char> GetComponents(Complex point, Dictionary<Complex, char> grid)
        {
            var neighbours = add.Select(x => x + point).ToArray();
            var canConnect = neighbours
                .Select((x, i) => grid.TryGetValue(x, out var k)
                                  && (validConnections[i].Contains(k)
                                      || k == '.'))
                .ToArray();
            var components = new HashSet<char> { 'F', '7', 'J', 'L', '-', '|' };
            for (var i = 0; i < 4; i++)
            {
                if (!canConnect[i])
                {
                    components.ExceptWith(validConnections[(i + 6) % 4]);
                }
                else if (grid[neighbours[i]] is not '.')
                {
                    components.IntersectWith(validConnections[(i + 6) % 4]);
                }
            }

            return components;
        }
    }

    public static long PuzzleTwo(string input)
    {
        var lines = input.Split(Environment.NewLine);
        var mainGrid = new Dictionary<Complex, char>();

        for (var j = 0; j < lines.Length; j++)
        {
            var line = lines[j];
            for (var i = 0; i < line.Length; i++)
            {
                mainGrid.Add(new(i, j), line[i]);
            }
        }

        var add = new Complex[]
        {
            new(1, 0),
            new(0, 1),
            new(-1, 0),
            new(0, -1)
        };

        var validConnections = new char[][]
        {
            ['7', 'J', '-'],
            ['L', 'J', '|'],
            ['F', 'L', '-'],
            ['F', '7', '|'],
        };

        var goal = mainGrid.Values.Count(x => x is not '#');

        Fill(mainGrid);

        var stack = new Stack<Dictionary<Complex, char>>();
        stack.Push(mainGrid);

        while (stack.Any())
        {
            var current = stack.Pop();

            var damaged = current.First(x => x.Value is '.').Key;

            var components = GetComponents(damaged, current);

            foreach (var component in components)
            {
                var newGrid = current.ToDictionary();
                newGrid[damaged] = component;
                Fill(newGrid);
                var circuits = GetCircuits(newGrid).Take(2).ToArray();

                if (circuits.Length == 0)
                {
                    stack.Push(newGrid);
                }
                else if (circuits.Length == 1 && circuits[0] == goal)
                {
                    mainGrid = newGrid;
                    stack.Clear();
                    break;
                }
            }
        }

        void Fill(Dictionary<Complex, char> grid)
        {
            int damaged;
            do
            {
                damaged = grid.Values.Count(x => x == '.');
                foreach (var (key, value) in grid)
                {
                    if (value != '.')
                    {
                        continue;
                    }

                    var components = GetComponents(key, grid).ToArray();

                    grid[key] = components.Length == 1 ? components[0] : '.';
                }

            } while (damaged != grid.Values.Count(x => x == '.'));
        }
        IEnumerable<char> GetComponents(Complex point, Dictionary<Complex, char> grid)
        {
            var neighbours = add.Select(x => x + point).ToArray();
            var canConnect = neighbours
                .Select((x, i) => grid.TryGetValue(x, out var k)
                                  && (validConnections[i].Contains(k)
                                      || k == '.'))
                .ToArray();
            var components = new HashSet<char> { 'F', '7', 'J', 'L', '-', '|' };
            for (var i = 0; i < 4; i++)
            {
                if (!canConnect[i])
                {
                    components.ExceptWith(validConnections[(i + 6) % 4]);
                }
                else if (grid[neighbours[i]] is not '.')
                {
                    components.IntersectWith(validConnections[(i + 6) % 4]);
                }
            }

            return components;
        }

        IEnumerable<int> GetCircuits(Dictionary<Complex, char> grid)
        {
            var gridComponents = grid
                .Where(x => x.Value is not '.' and not '#')
                .Select(x => x.Key)
                .ToList();

            while (gridComponents.Any())
            {
                var start = gridComponents.First();
                var seen = new HashSet<Complex>();
                var circuitComplete = false;
                var length = 0;

                var s = new Stack<Complex>();
                s.Push(start);

                while (s.Count != 0)
                {
                    var current = s.Pop();
                    if (!seen.Add(current))
                    {
                        circuitComplete = true;
                        break;
                    }

                    var trace = grid[current];
                    if (trace is '.')
                    {
                        continue;
                    }
                    gridComponents.Remove(current);
                    length++;

                    Complex[] moves = trace switch
                    {
                        'F' => [add[0], add[1]],
                        '7' => [add[1], add[2]],
                        'J' => [add[2], add[3]],
                        'L' => [add[3], add[0]],
                        '-' => [add[0], add[2]],
                        '|' => [add[1], add[3]],
                    };

                    foreach (var move in moves)
                    {
                        var neighbour = current + move;
                        if (!seen.Contains(neighbour))
                        {
                            s.Push(neighbour);
                        }
                    }
                }

                if (circuitComplete)
                {
                    yield return length;
                }
            }
        }

        var sum = 0L;
        foreach (var (key, value) in mainGrid)
        {
            var time = value switch
            {
                '|' => 2,
                '-' => 3,
                'F' => 5,
                '7' => 7,
                'L' => 11,
                'J' => 13,
                _ => 0
            };

            sum += time * (1 + (long)key.Imaginary + (long)key.Real * 1000);;
        }

        return sum;
    }
}