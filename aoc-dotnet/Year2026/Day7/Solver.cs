using System.Collections.Immutable;
using System.IO.MemoryMappedFiles;
using System.Numerics;
using System.Text.RegularExpressions;

namespace aoc_dotnet.Year2026.Day7;

public class Solver: SolverInterface
{
    public string Part1(string[] input)
    {
        var map = BuildMap(input);
        var shovel = map["SHOVEL"];
        return string.Join(",", shovel);
    }

    public string Part2(string[] input)
    {
        var map = BuildMap(input);
        var allKeys = Regex.Matches(string.Join("\n", input), "[A-Z]+").Select(m => m.Value).Distinct().ToArray();
        var unresolvedKeys = allKeys.Where(x => !map.ContainsKey(x)).Order().ToList();
        Console.WriteLine($"Total keys: {allKeys.Length}, unresolved: {unresolvedKeys.Count}");
        Console.WriteLine(string.Join(",", unresolvedKeys));
        return string.Join(",", map["X"]);
    }

    private Dictionary<string, int[]> BuildMap(string[] input)
    {
        var map = new Dictionary<string, int[]>();
        var foundSomething = 0;
        while (foundSomething < 10)
        {
            foundSomething++;
            foreach (var line in input)
            {
                var subject = line.Split(" ")[0];
                var depends = Regex.Matches(line, @"[A-Z]+").Select(m => m.Value).Skip(1).ToArray();
                var ints = Regex.Matches(line, @"-?\d+").Select(m => int.Parse(m.Value)).ToArray();
                if (map.ContainsKey(subject) && depends.All(map.ContainsKey)) continue;
                
                if (line.Contains(" is at"))
                {
                    map[subject] = ints;
                    foundSomething = 0;
                    continue;
                }

                if (line.Contains("from"))
                {
                    if (map.ContainsKey(subject))
                    {
                        var newSubject = depends[0];
                        depends = [subject];
                        subject = newSubject;
                        ints = ints.Select(i => 0 - i).ToArray();
                        Console.WriteLine($"Resolving {subject} using jiggery pokery");
                    }
                    if (depends.Any(d => !map.ContainsKey(d))) continue;
                    var fromPoint = map[depends[0]];
                    map[subject] = [fromPoint[0] + ints[0], fromPoint[1] + ints[1]];
                    foundSomething = 0;
                    continue;
                }

                if ((!map.ContainsKey(subject) && !depends.All(map.ContainsKey)) ||
                    (map.ContainsKey(subject) && !depends.Any(map.ContainsKey))) continue;
                // if backwards resolving, find delta between the know depend and subject, then add the same again to get the other point
                if (map.ContainsKey(subject))
                { 
                    var knownDependency = depends.First(map.ContainsKey);
                    var unknownDependency = depends.First(x => !map.ContainsKey(x));
                    var deltaY = map[subject][0] - map[knownDependency][0];
                    var deltaX = map[subject][1] - map[knownDependency][1];
                    map[unknownDependency] = [map[subject][0] + deltaY, map[subject][1] + deltaX];
                    Console.WriteLine($"Resolved {unknownDependency} using jiggery pokery");
                }
                else
                {
                    if (depends.Any(d => !map.ContainsKey(d))) continue;
                    int[] ys = [map[depends[0]][0], map[depends[1]][0]];
                    int[] xs = [map[depends[0]][1], map[depends[1]][1]];
                    var deltaY = ys.Max() - ys.Min();
                    var deltaX = xs.Max() - xs.Min();
                    map[subject] = [ys.Min() + (deltaY >> 1), xs.Min() + (deltaX >> 1)];
                }
                foundSomething = 0;
            }
        }

        return map;
    }
    
    
}
