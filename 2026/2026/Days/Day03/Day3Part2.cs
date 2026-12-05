using _2026.Structure;

namespace _2026.Days.Day03;

public class Day3Part2 : Part
{
    public override string Run(string input)
    {
        var map = GetMap(input);
        var result = 0L;
        var trees = new List<(int x, int y)>();
        
        for (var i = 0; i < map.Length; i++)
        {
            for (var j = 0; j < map[i].Length; j++)
            {
                if (map[i][j] == "#")
                {
                    trees.Add((j, i));
                }
            }
        }

        foreach (var treeA in trees)
        {
            foreach (var treeB in trees)
            {
                if (treeA == treeB)
                {
                    continue;
                }

                var dx = treeB.x - treeA.x;
                var dy = treeB.y - treeA.y;
                
                var treeC = (treeB.x - dy, treeB.y + dx);
                var treeD = (treeA.x - dy, treeA.y + dx);

                if (trees.Contains(treeC) && trees.Contains(treeD))
                {
                    result++;
                }
            }
        }
        
        return ((int)(result / 4)).ToString();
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
}