namespace aoc_dotnet.Year2026.Day4;

public class Solver : SolverInterface
{
    public string Part1(string[] input)
    {
        var total = 0;
        foreach (var line in input)
        {
            var trimmed = line.TrimEnd('?');
            var thisTotal = 1;
            if (trimmed.Length > 0) thisTotal = FindRepeatedPattern(trimmed).Length;
            total += thisTotal;
        }

        return "" + total;
    }

    public string Part2(string[] input)
    {
        var trimmed = string.Join("", input).TrimEnd('?');
        var total = FindRepeatedPattern(trimmed).Length;

        return "" + total;
    }

    private string FindRepeatedPattern(string label)
    {
        for (var i = 1; i < label.Length; i++)
        {
            var x = FindRepeatedPattern(label, i);
            if (x != "") return x;
        }

        return label;
    }

    private string FindRepeatedPattern(string label, int length)
    {
        var positions = new Dictionary<int, HashSet<char>>(Enumerable.Range(0, length).Select(x =>
            new KeyValuePair<int, HashSet<char>>(x,
                [])));
        for (var offset = 0; offset < label.Length; offset += length)
        {
            var thisLength = label.Length - offset;
            var thisPart = label.Substring(offset, Math.Min(thisLength, length));
            for (var i = 0; i < thisPart.Length; i++)
            {
                if (thisPart[i] != '?') positions[i].Add(thisPart[i]);
            }
        }

        return positions.All(p => p.Value.Count < 2) ? label.Substring(0, length) : "";
    }
}