using System.Numerics;
using _2026.Structure;
namespace _2026.Days.Day11;

public class Day11Part1 : Part
{
    public override string Run(string input)
    {
        var acc = 2026L;

        var instructions = input.Replace("\r", "");
        var rows = instructions.Split("\n");

        foreach (var row in rows)
        {
            if (row.Contains("if"))
            {
                var data = row.Split(" ");
                var operation = data[^2];
                var number = long.Parse(data[^1]);
                if ((operation != "<" || acc >= number) && (operation != ">" || acc <= number)) continue;
                operation = data[^6];
                if (data[^5] == "acc")
                {
                    number = long.Parse(data[^7]);
                    if (operation == "-")
                    {
                        acc = number - acc;
                    }
                    else
                    {
                        acc = number + acc;
                    }
                }
                else
                {
                    number = long.Parse(data[^5]);
                    if (operation == "-")
                    {
                        acc -= number;
                    }
                    else
                    {
                        acc += number;
                    }
                }
            }
            else
            {
                var data = row.Split(" ");
                var operation = data[^2];
                if (data[^1] == "acc")
                {
                    var number = long.Parse(data[^3]);
                    if (operation == "-")
                    {
                        acc = number - acc;
                    }
                    else
                    {
                        acc = number + acc;
                    }
                }
                else
                {
                    var number = long.Parse(data[^1]);
                    if (operation == "-")
                    {
                        acc -= number;
                    }
                    else
                    {
                        acc += number;
                    }
                }
            }
        }
        
        return acc.ToString();
    }
}