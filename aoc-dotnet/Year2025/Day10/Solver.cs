namespace aoc_dotnet.Year2025.Day10;

public class Solver: SolverInterface
{
    public string Part1(string[] input)
    {
        var r = 0;
        foreach (var line in input)
        {
            var (target, transforms, _) = ParseInputLine(line);
            var d = FindFewest(transforms.Select(x => Convert.ToInt32(x, 2)).ToList(), 0, [], 0);
            r += d[target];
        }

        return "" + r;
    }

    public string Part2(string[] input)
    {
        var r = 0;
        foreach (var line in input)
        {
            var (_, transforms, joltages) = ParseInputLine(line);
            var startState = Enumerable.Repeat(0, joltages.Count).ToList();
            r += FindFewestPart2(joltages, transforms.Select(t => t.ToCharArray().Select(x => int.Parse(""+x)).ToList()).ToList(), startState, 0);
        }

        return "" + r;
    }

    private Dictionary<int, int> FindFewest(List<int> transforms, int currentState, Dictionary<int, int> seenStates, int presses)
    {
        foreach (var transform in transforms)
        {
            var thisCost = presses + 1;
            var nextState = currentState ^ transform;
            if (seenStates.TryGetValue(nextState, out var lastCost))
            {
                if (lastCost <= thisCost) continue;
            }

            seenStates[nextState] = thisCost;
            seenStates = FindFewest(transforms, nextState, seenStates, thisCost);
        }

        return seenStates;
    }
    
    private int FindFewestPart2(List<int> target, List<List<int>> transforms, List<int> currentState, int presses)
    {
        foreach (var transform in transforms)
        {
            var thisCost = presses + 1;
            var nextState = AddStates(currentState, transform);
            if (IsImpossible(target, nextState)) continue;

            var o = FindFewestPart2(target, transforms, nextState, thisCost);
            if (o > 0) return o;
        }

        return -1;
    }

    private bool IsImpossible(List<int> target, List<int> state)
    {
        return !target.Where((t, i) => t <= state[i]).Any();
    }

    private List<int> AddStates(List<int> a, List<int> b)
    {
        return a.Select((t, i) => t + b[i]).ToList();
    }

    private (int, List<string>, List<int>) ParseInputLine(string input)
    {
        var transforms = new List<string>();
        
        // [.##.] (3) (1,3) (2) (2,3) (0,2) (0,1) {3,5,4,7}

        var parts = input.Split(" ");
        var patLength = parts[0][1..^1].Length;
        var target = Convert.ToInt32(parts[0][1..^1].Replace(".", "0").Replace("#", "1"), 2);
        var ts = parts[1..^1];
        foreach (var t in ts)
        {
            var t2 = t[1..^1];
            var ns = t2.Split(",").Select(int.Parse).Order().ToList();
            var r = "";
            for (var i = 0; i < patLength; i++) r += ns.Contains(i) ? "1" : "0";
            transforms.Add(r);
        }
        
        var joltages = parts[^1][1..^1].Split(",").Select(int.Parse).ToList();

        return (target, transforms, joltages);
    }
    
}