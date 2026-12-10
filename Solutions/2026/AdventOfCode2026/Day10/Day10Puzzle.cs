namespace AdventOfCode2026.Day10;

public class Day10Puzzle : Puzzle
{
    public override async Task<string> PuzzleOne()
    {
        var input = await GetInput();

        return Day10Solver.PuzzleOne(input).ToString();
    }

    public override async Task<string> PuzzleTwo()
    {
        var input = await GetInput();

        return Day10Solver.PuzzleTwo(input).ToString();
    }

    private async Task<string> GetInput()
    {
        var resource = $"{GetType().Namespace}.Input.txt";
        return await ReadResource(resource);
    }
}