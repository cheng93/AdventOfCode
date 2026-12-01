using AdventOfCode2026.Day01;
using AdventOfCode2026.Day02;

namespace AdventOfCode2026;

public class Year2026PuzzleFactory : IPuzzleFactory
{
    public IPuzzle Create(int day)
        => day switch
        {
            1 => new Day01Puzzle(),
            2 => new Day02Puzzle(),
            _ => throw new ArgumentException(nameof(day))
        };
}
