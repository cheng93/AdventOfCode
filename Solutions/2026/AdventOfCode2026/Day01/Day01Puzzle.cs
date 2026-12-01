namespace AdventOfCode2026.Day01;

public class Day01Puzzle : Puzzle
{
    public override async Task<string> PuzzleOne()
    {
        var input = await GetInput();

        return Day01Solver.PuzzleOne(input).ToString();
    }

    public override async Task<string> PuzzleTwo()
    {
        var input = await GetInput();

        return Day01Solver.PuzzleTwo(input).ToString();
    }

    private async Task<string> GetInput()
    {
        var resource = $"{GetType().Namespace}.Input.txt";
        return await ReadResource(resource);
    }
}