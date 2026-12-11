using _2026.Structure;
namespace _2026.Days.Day11;

public class Day11Part2 : Part
{
public override string Run(string input)
{
    const long target = 2026L;
    const long negInf = long.MinValue / 4, posInf = long.MaxValue / 4;

    var rows = input.Replace("\r", "").Split("\n");
    
    var set = new List<(long low, long high)> { (target, target) };

    for (var i = rows.Length - 1; i >= 0; i--)
    {
        var data = rows[i].Split(" ");
        
        var isSubstraction = data[2] != "acc";
        var number = long.Parse(isSubstraction ? data[2] : data[4]);
        
        var inverse = set
            .Select(r => isSubstraction ? (low: number - r.high, high: number - r.low) : (low: r.low - number, high: r.high - number))
            .ToList();

        List<(long low, long high)> next;
        if (Row(data).Contains("if"))
        {
            var operation = data[^2];
            number = long.Parse(data[^1]);
            
            var (tLow, tHigh) = operation == "<" ? (negInf, number - 1) : (number + 1, posInf);
            var (fLow, fHigh) = operation == "<" ? (number, posInf) : (negInf, number);

            next = Clip(inverse, tLow, tHigh);
            next.AddRange(Clip(set, fLow, fHigh));
        }
        else
        {
            next = inverse;
        }

        set = Merge(next);
    }

    return set.Sum(r => r.high - r.low + 1).ToString();

    static string Row(string[] d) => string.Join(" ", d);

    static List<(long low, long high)> Clip(List<(long low, long high)> ranges, long low, long high) =>
        ranges
            .Select(r => (low: Math.Max(r.low, low), high: Math.Min(r.high, high)))
            .Where(r => r.low <= r.high)
            .ToList();

    static List<(long low, long high)> Merge(List<(long low, long high)> ranges)
    {
        var result = new List<(long low, long high)>();
        foreach (var r in ranges.OrderBy(r => r.low))
        {
            if (result.Count > 0 && r.low <= result[^1].high + 1)
                result[^1] = (result[^1].low, Math.Max(result[^1].high, r.high));
            else
                result.Add(r);
        }
        return result;
    }
}
}