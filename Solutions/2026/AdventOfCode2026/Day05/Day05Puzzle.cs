namespace AdventOfCode2026.Day05;

public class Day05Puzzle : Puzzle
{
    public override async Task<string> PuzzleOne()
    {
        var input = await GetInput();

        return Day05Solver.PuzzleOne(input).ToString();
    }

    public override async Task<string> PuzzleTwo()
    {
        var input = await GetInput();

        return Day05Solver.PuzzleTwo(input).ToString();
    }

    private async Task<string> GetInput()
    {
        var resource = $"{GetType().Namespace}.Input.txt";
        return await ReadResource(resource);
    }
}