namespace aoc_dotnet.Year2026.Day5;

public class Solver: SolverInterface
{
    public string Part1(string[] input)
    {
        var instructions = input[0].Split(' ');
        return PressButtons(instructions, instructions, "0", 0).Distinct().Select(int.Parse).Sum().ToString();
    }

    public string Part2(string[] input)
    {
        var instructions = input[0].Split(' ');
        // 4452373 too low
        return PressButtonsV2(instructions).Distinct().Select(int.Parse).Sum().ToString();
    }

    private List<string> PressButtons(string[] buttons, string[] worthPressingAtZero, string start, int pressCount, int maxPresses = 3)
    {
        var possibilities = new List<string>([start]);
        var toLoop = start == "0" ? worthPressingAtZero : buttons;
        foreach (var button in toLoop)
        {
            var thisValue = Operate(start, button);
            if (int.Parse(thisValue) > 9999) continue;
            possibilities.Add(thisValue);
            if (maxPresses < 0 || pressCount < (maxPresses -1)) possibilities.AddRange(PressButtons(buttons, worthPressingAtZero, thisValue, pressCount + 1, maxPresses));
        }
        return possibilities;
    }
    
    private List<string> PressButtonsV2(string[] buttons)
    {
        var seen = new Dictionary<string, bool>()
        {
            ["0"] = true,
        };
        var newValues = new List<string>(["0"]);
        while (newValues.Count > 0)
        {
            var nextNewValues = new List<string>();
            foreach (var value in newValues)
            {
                foreach (var button in buttons)
                {
                    var thisValue = Operate(value, button);
                    if (int.Parse(thisValue) > 9999 || seen.ContainsKey(thisValue)) continue;
                    seen.Add(thisValue, true);
                    nextNewValues.Add(thisValue);
                }
            }
            newValues = nextNewValues;
        }

        return seen.Keys.ToList();
    }

    private string Operate(string value, string button)
    {
        // [bksp]: When pressed, removes the rightmost digit of the displayed value. (If the displayed value only had one digit, the value becomes 0 instead.) If the screen currently shows 26, pushing [bksp] would change the value to 2; pushing [bksp] a second time would change the value to 0, and pushing [bksp] again would leave the value as 0.
        if (button == "[bksp]") return value == "0" ? "0" : value.Length == 1 ? "0" : value[..^1];
        // [oct]: When pressed, replaces the displayed value with the digits of its octal representation. If the screen currently shows 123, pushing [oct] would change the value to 173; pushing [oct] a second time would change the value to 255.
        if (button == "[oct]") return Convert.ToString(long.Parse(value), 8);
        // [A]: When pressed, appends A to the displayed value. (If the displayed value was 0, it is replaced with A instead.) So, if the screen currently shows 0, pushing [3] once would change the value to 3, and pushing it a second time would change the value to 33.
        if (button.Length == 3) return value == "0" ? ""+button[1] : value + button[1];
        // [*A]: When pressed, multiplies the displayed value by A. If the screen currently shows 0, pushing [*11] once would leave the value as 0; if the screen currently shows 123, pushing [*11] would change the value to 1353.
        if (button.Length == 4 && button[1] == '*') return (long.Parse(value) * long.Parse(""+button[2])).ToString();
        // [/A]: When pressed, divides the displayed value by A, rounded down. If the screen currently shows 118, pushing [/7] would change the value to 16; pushing [/7] again would change the value to 2.
        if (button.Length == 4 && button[1] == '/') return (long.Parse(value) / long.Parse(""+button[2])).ToString();
        // [A->B]: When pressed, replaces all instances of A in the displayed value with B. If the screen currently shows 101, pushing [1->8] would change the value to 808. If the screen currently shows 0, pushing [0->8] would change the value to 8.
        if (button.Length == 6) return value.Replace(button[1], button[4]);
        return value;
    }
}