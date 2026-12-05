using _2026.Structure;

namespace _2026.Days.Day02;

public class Day2Part2 : Part
{
    public override string Run(string input)
    {

        var result = 0;
        var actualPosition = 0;

        var positions = input.ToList();
        positions = positions.OrderByDescending(x => GetDistance(0, GetPosition(x))).ToList();

        for (var i = 0; i < positions.Count; i++)
        {
            var nextPosition = GetPosition(positions[i]);
            result += GetDistance(actualPosition, nextPosition);
            actualPosition = nextPosition;
        }

        return result.ToString();
    }

    private static int GetPosition(char letter)
    {
        return letter switch
        {
            'r' => 0,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            _ => 0
        };
    }

    private static int GetDistance(int pos1, int pos2)
    {
        if (pos1 == pos2)
        {
            return 6;
        }

        if (pos1 < pos2)
        {
            return pos2 - pos1;
        }
        
        return 6 - pos1 + pos2;
    }
}