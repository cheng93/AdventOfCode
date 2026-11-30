namespace AdventOfCode2026;

public class Year2026PuzzleFactory : IPuzzleFactory
{
    public IPuzzle Create(int day)
        => day switch
        {
            _ => throw new ArgumentException(nameof(day))
        };
}
