using _2026.Structure;

namespace _2026.Days.Day03;

public class Day3Part2 : Part
{
    public override string Run(string input)
    {
        var rows = input.Split("\r\n");
        var h = rows.Length;
        var w = rows[0].Length;

        var tree = new bool[h * w];
        for (var y = 0; y < h; y++)
        for (var x = 0; x < w; x++)
            tree[y * w + x] = rows[y][x] == '#';

        var result = 0L;

        for (var y = 0; y < h; y++)
        {
            for (var x = 0; x < w; x++)
            {
                if (!tree[y * w + x]) continue;
                
                for (var dy = 0; dy <= x && dy < h - 1 - y; dy++)
                {
                    var maxDx = Math.Min(w - 1 - x, h - 1 - y - dy);

                    for (var dx = 1; dx <= maxDx; dx++)
                    {
                        if (tree[(y + dy) * w + (x + dx)] &&
                            tree[(y + dy + dx) * w + (x + dx - dy)] &&
                            tree[(y + dx) * w + (x - dy)])
                        {
                            result++;
                        }
                    }
                }
            }
        }

        return result.ToString();
    }
}