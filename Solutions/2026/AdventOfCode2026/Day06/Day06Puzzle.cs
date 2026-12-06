namespace AdventOfCode2026.Day06;

public class Day06Puzzle : Puzzle
{
    public override async Task<string> PuzzleOne()
    {
        var input = await GetInput();

        return Day06Solver.PuzzleOne(input).ToString();
    }

    public override async Task<string> PuzzleTwo()
    {
        var input = await GetInput();

        return Day06Solver.PuzzleTwo(input).ToString();
    }

    private async Task<string> GetInput()
    {
        var resource = $"{GetType().Namespace}.Input.txt";
        return await ReadResource(resource);
    }
}