namespace AdventOfCode2026.Day08;

public class Day08Puzzle : Puzzle
{
    public override async Task<string> PuzzleOne()
    {
        var input = await GetInput();

        return Day08Solver.PuzzleOne(input).ToString();
    }

    public override async Task<string> PuzzleTwo()
    {
        var input = await GetInput();

        return Day08Solver.PuzzleTwo(input).ToString();
    }

    private async Task<string> GetInput()
    {
        var resource = $"{GetType().Namespace}.Input.txt";
        return await ReadResource(resource);
    }
}