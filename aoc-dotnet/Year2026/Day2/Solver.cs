using System.Collections.Immutable;

namespace aoc_dotnet.Year2026.Day2;

public class Solver: SolverInterface
{
    public string Part1(string[] input)
    {
        return "" + GetDist(input[0].ToCharArray(), CalculateDistances());
    }

    public string Part2(string[] input)
    {
        var occurrences = input[0].ToCharArray().Aggregate(new Dictionary<char, int>(), (a, c) =>
        {
            a.TryAdd(c, 0);
            a[c]++;
            return a;
        });
        var distances = CalculateDistances();
        var result = 0;
        var current = 'r';
        while (occurrences.Count > 0)
        {
            var toUse = occurrences.Keys.OrderByDescending(x => distances[current][x]).First();
            result += distances[current][toUse] + (6 * (occurrences[toUse] - 1));
            current = toUse;
            occurrences.Remove(toUse);
        }

        return "" + result;
    }

    private int GetDist(char[] program, Dictionary<char, Dictionary<char, int>> distances)
    {
        return program.Aggregate(0, (a, c) => a + distances["roygbv"[a % 6]][c]);
    }

    private Dictionary<char, Dictionary<char, int>> CalculateDistances()
    {
        var layout = "roygbv".ToCharArray();
        var indexes = layout.Select((c, i) => new KeyValuePair<char,int>(c, i)).ToImmutableDictionary();
        var distances = new Dictionary<char, Dictionary<char, int>>();
        foreach (var from in layout)
        {
            distances.TryAdd(from, new Dictionary<char, int>());
            foreach (var to in layout)
            {
                var dist = from == to ? 6 : (6 - indexes[from] + indexes[to]) % 6;
                distances[from].TryAdd(to, dist);
            }
        }

        return distances;
    }
}