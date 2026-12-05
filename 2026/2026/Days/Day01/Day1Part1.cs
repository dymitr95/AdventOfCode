using _2026.Structure;

namespace _2026.Days.Day01;

public class Day1Part1 : Part
{
    
    public override string Run(string input)
    {
        var values = FillValues(input);
        var sorted = values.OrderBy(x => x.Value).ToDictionary();
        var mostCommonElements = sorted.Take(new Range(sorted.Count - 3, sorted.Count));
        var result = mostCommonElements.Aggregate(1, (x, y) => x * y.Key);
        return result.ToString();
    }

    private static Dictionary<int, int> FillValues(string input)
    {
        Dictionary<int,int> values = new();

        var splitInput = input.Split("\r\n");

        foreach (var value in splitInput)
        {
            var intValue = int.Parse(value);

            if (!values.TryAdd(intValue, 1))
            {
                values[intValue] += 1;
            }
        }
        
        return values;
    }
}