namespace aoc_dotnet.Year2026.Day1;

public class Solver: SolverInterface
{
    public string Part1(string[] input)
    {
        return "" + input.Select(int.Parse).GroupBy(x => x).OrderByDescending(g => g.Count()).Take(3).Aggregate(1, (i, p) => i * p.Key);
    }

    public string Part2(string[] input)
    {
        return "" + input.Select(int.Parse).GroupBy(x => x).OrderBy(g => g.Count()).Take(3).Aggregate(1, (i, p) => i * p.Key);
    }
}