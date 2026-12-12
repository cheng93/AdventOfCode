using AdventOfCode2026.Day01;
using AdventOfCode2026.Day02;
using AdventOfCode2026.Day03;
using AdventOfCode2026.Day04;
using AdventOfCode2026.Day05;
using AdventOfCode2026.Day06;
using AdventOfCode2026.Day08;
using AdventOfCode2026.Day09;
using AdventOfCode2026.Day10;
using AdventOfCode2026.Day11;

namespace AdventOfCode2026;

public class Year2026PuzzleFactory : IPuzzleFactory
{
    public IPuzzle Create(int day)
        => day switch
        {
            1 => new Day01Puzzle(),
            2 => new Day02Puzzle(),
            3 => new Day03Puzzle(),
            4 => new Day04Puzzle(),
            5 => new Day05Puzzle(),
            6 => new Day06Puzzle(),
            8 => new Day08Puzzle(),
            9 => new Day09Puzzle(),
            10 => new Day10Puzzle(),
            11 => new Day11Puzzle(),
            _ => throw new ArgumentException(nameof(day))
        };
}
