namespace AdventOfCode2026.Day02;

public static class Day02Solver
{
    public static long PuzzleOne(string input)
    {
        var distance = 0L;
        const string pattern = "roygbv";
        var current = 'r';
        foreach (var waypoint in input)
        {
            distance += ((pattern.IndexOf(waypoint) + pattern.Length - pattern.IndexOf(current) - 1) % pattern.Length) + 1;
            current = waypoint;
        }

        return distance;
    }

    public static long PuzzleTwo(string input)
    {
        const string pattern = "roygbv";
        var waypoints = input
            .CountBy(x => x)
            .ToDictionary();
        foreach (var waypoint in pattern)
        {
            waypoints.TryAdd(waypoint, 0);
        }
        var distance = 0L;
        var current = 'r';

        while (waypoints.Values.Any(x => x > 0))
        {
            for (var i = 0; i < 6; i++)
            {
                var waypoint = pattern[(pattern.IndexOf(current) - i + waypoints.Count) % waypoints.Count];
                if (waypoints[waypoint] > 0)
                {
                    waypoints[waypoint]--;
                    distance += waypoints.Count - i;
                    current = waypoint;
                    break;
                }
            }
        }

        return distance;
    }
}