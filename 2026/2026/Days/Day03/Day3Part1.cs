using _2026.Structure;

namespace _2026.Days.Day03;

public class Day3Part1 : Part
{
    public override string Run(string input)
    {
        var map = GetMap(input);
        var result = 0;
        
        for (var i = 0; i < map.Length - 1; i++)
        {
            for (var j = 0; j < map[i].Length - 1; j++)
            {
                if (map[i][j] != "#")
                {
                    continue;
                }
                result += CalculateSquaresForTree(j, i, map);
            }
        }
        
        return result.ToString();
    }

    private static string[][] GetMap(string input)
    {
        var splitted = input.Split("\r\n");
        var map = new string[splitted.Length][];

        for (var i = 0; i < splitted.Length; i++)
        {
            for (var j = 0; j < splitted[i].Length; j++)
            {
                if (j == 0)
                {
                    map[i] = new string[splitted[i].Length];
                }

                map[i][j] = splitted[i][j].ToString();
            }
        }
        
        return map;
    }

    private static int CalculateSquaresForTree(int x, int y, string[][] map)
    {
        var count = 0;
        var actualX = x;
        var actualY = y;

        while (actualX + 1 < map[0].Length && actualY + 1 < map.Length)
        {
            actualX += 1;
            actualY += 1;

            if (map[actualY][actualX] != "#")
            {
                continue;
            }

            if (IsSquare(x, y, actualX, actualY, map))
            {
                count++;
            }
        }
        
        return count;
    }

    private static bool IsSquare(int startX, int startY, int endX, int endY, string[][] map)
    {
        return map[startY][endX] == "#" && map[endY][startX] == "#";
    }
}