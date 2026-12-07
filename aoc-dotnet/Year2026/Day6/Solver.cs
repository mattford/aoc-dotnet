using System.Collections.Immutable;
using System.Numerics;
using System.Text.RegularExpressions;

namespace aoc_dotnet.Year2026.Day6;

public class Solver : SolverInterface
{
    public string Part1(string[] input)
    {
        var grid = BuildGrid(input);
        var maxY = grid.Max(kv => kv.Key.Imaginary);
        var maxX = grid.Max(kv => kv.Key.Real);
        return "" + grid[Complex.ImaginaryOne * (maxY / 2) + (maxX / 2)];
    }

    public string Part2(string[] input)
    {
        var pos = TestPositions(BuildGrid(input));
        return $"{pos.Real}, {pos.Imaginary}";
    }


    private Complex TestPositions(Dictionary<Complex, int> grid)
    {
        var positions = new List<Complex>([
            Complex.ImaginaryOne * 30 + 47,
            Complex.ImaginaryOne * 59 + 29,
            Complex.ImaginaryOne * 35 + 56,
        ]);

        var possibles = new List<Dictionary<Complex, int>>([
            grid,
            FlipGrid(grid),
            RotateGrid(grid),
            FlipGrid(RotateGrid(grid)),
            RotateGrid(RotateGrid(grid)),
            FlipGrid(RotateGrid(RotateGrid(grid))),
            RotateGrid(RotateGrid(RotateGrid(grid))),
            FlipGrid(RotateGrid(RotateGrid(RotateGrid(grid))))
        ]);

        var diffs = new List<Complex>([
            Complex.ImaginaryOne * (positions[0].Imaginary - positions[1].Imaginary) +
            (positions[0].Real - positions[1].Real),
            Complex.ImaginaryOne * (positions[1].Imaginary - positions[2].Imaginary) +
            (positions[1].Real - positions[2].Real),
        ]);

        foreach (var thisGrid in possibles)
        {
            var thisPositions = Enumerable.Range(1, 3).Select(i => thisGrid.First(kv => kv.Value == i).Key).ToList();
            var thisDiffs = new List<Complex>([
                Complex.ImaginaryOne * (thisPositions[0].Imaginary - thisPositions[1].Imaginary) +
                (thisPositions[0].Real - thisPositions[1].Real),
                Complex.ImaginaryOne * (thisPositions[1].Imaginary - thisPositions[2].Imaginary) +
                (thisPositions[1].Real - thisPositions[2].Real),
            ]);
            if (thisDiffs[0] == diffs[0] && thisDiffs[1] == diffs[1])
            {
                var onePos = thisGrid.First(kv => kv.Value == 1).Key;
                var unshifted = thisGrid.First(kv => kv.Value == 2026).Key;
                var distY = unshifted.Imaginary - onePos.Imaginary;
                var distX = unshifted.Real - onePos.Real;
                return Complex.ImaginaryOne * (positions[0].Imaginary + distY) + (positions[0].Real + distX);
            }
        }

        return Complex.Zero;
    }

    private Dictionary<Complex, int> FlipGrid(Dictionary<Complex, int> grid)
    {
        var maxX = grid.Max(kv => kv.Key.Real);
        return grid.ToDictionary(kv => Complex.ImaginaryOne * kv.Key.Imaginary + (maxX - kv.Key.Real), kv => kv.Value);
    }

    private Dictionary<Complex, int> RotateGrid(Dictionary<Complex, int> grid)
    {
        var maxY = grid.Max(kv => kv.Key.Imaginary);
        var maxX = grid.Max(kv => kv.Key.Real);
        var centreY = maxY / 2;
        var centreX = maxX / 2;
        return grid.ToDictionary(kv =>
        {
            // subtract the centre
            var oy = kv.Key.Imaginary - centreY;
            var ox = kv.Key.Real - centreX;

            // apply the rule
            var y = 0 - ox;
            var x = oy;

            return Complex.ImaginaryOne * (y + centreY) + x + centreX;
        }, kv => kv.Value);
    }

    private Dictionary<Complex, int> BuildGrid(string[] input)
    {
        var lights = GetLights(input);
        var corners = lights.Where(kv => kv.Value.Count == 2).ToList();
        var coord = Complex.Zero;
        var vec = Complex.Zero + 1;
        var current = corners[0].Key;
        var grid = new Dictionary<Complex, int>()
        {
            [coord] = corners[0].Key,
        };

        while (lights.Any(kv => !grid.ContainsValue(kv.Key) && kv.Value.Count <= 3 && kv.Value.Contains(current)))
        {
            var next = lights.First(kv =>
                !grid.ContainsValue(kv.Key) && kv.Value.Count <= 3 && kv.Value.Contains(current)).Key;
            coord += vec;
            grid[coord] = next;
            current = next;
            if (corners.Any(kv => kv.Key == next)) vec *= Complex.ImaginaryOne;
        }

        var maxY = grid.Max(kv => kv.Key.Imaginary);
        var maxX = grid.Max(kv => kv.Key.Real);

        for (var y = 1; y <= maxY; y++)
        {
            for (var x = 1; x <= maxX; x++)
            {
                var here = Complex.ImaginaryOne * y + x;
                if (grid.ContainsKey(here)) continue;
                var k = lights.First(l => !grid.ContainsValue(l.Key) &&
                                          l.Value.Contains(grid[here - Complex.ImaginaryOne]) &&
                                          l.Value.Contains(grid[here - 1]));
                grid[here] = k.Key;
            }
        }

        return grid;
    }

    private ImmutableDictionary<int, List<int>> GetLights(string[] input)
    {
        var dict = new Dictionary<int, List<int>>();
        foreach (var line in input)
        {
            var ints = Regex.Matches(line, @"\d+").Select(m => int.Parse(m.Value)).ToList();
            dict.TryAdd(ints[0], []);
            dict[ints[0]].AddRange(ints[1..]);
            foreach (var o in ints[1..])
            {
                dict.TryAdd(o, []);
                dict[o].Add(ints[0]);
            }
        }

        return dict.Select(kvp => new KeyValuePair<int, List<int>>(kvp.Key, kvp.Value.Distinct().ToList()))
            .ToImmutableDictionary();
    }
}