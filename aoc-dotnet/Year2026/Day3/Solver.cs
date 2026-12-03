using System.Collections.Immutable;
using System.Numerics;

namespace aoc_dotnet.Year2026.Day3;

public class Solver: SolverInterface
{
    public string Part1(string[] input)
    {
        return "" + FindSquares(input, true);
}

    public string Part2(string[] input)
    {
        return "" + FindSquares(input, false);
    }

    private int FindSquares(string[] input, bool constrainToGrid)
    {
        var trees = (
            from y in Enumerable.Range(0, input.Length)
            from x in Enumerable.Range(0, input[y].Length)
            where input[y][x] == '#'
            select Complex.ImaginaryOne * y + x
        ).ToImmutableDictionary(x => x, _ => 1);
        var found = new Dictionary<string, int>();
        foreach (var (tree, _) in trees)
        {
            foreach (var (otherTree, _) in trees)
            {
                if (tree == otherTree) continue;
                var dist = Complex.ImaginaryOne * (otherTree.Imaginary - tree.Imaginary) + (otherTree.Real - tree.Real);
                if (constrainToGrid && dist.Imaginary != 0 && dist.Real != 0) continue;
                var points = new List<Complex>([tree, otherTree, otherTree + RotateVector(dist), otherTree + RotateVector(dist) + RotateVector(RotateVector(dist))]);
                if (points.All(trees.ContainsKey))
                {
                    var key = string.Join(";",
                        points.OrderBy(x => x.Imaginary).ThenBy(x => x.Real).Select(x => x.Imaginary + "," + x.Real));
                    found.TryAdd(key, 1);
                };
            }
        }

        return found.Count;
    }

    private Complex RotateVector(Complex vector)
    {
        return vector * Complex.ImaginaryOne;
    }
}