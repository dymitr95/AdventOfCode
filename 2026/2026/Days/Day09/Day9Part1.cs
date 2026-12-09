using _2026.Structure;

namespace _2026.Days.Day09;

public class Day9Part1 : Part
{
    private static readonly int[] Dr = [-1, 0, 1, 0];
    private static readonly int[] Dc = [0, 1, 0, -1];

    private static readonly Dictionary<char, (int a, int b)> Shapes = new()
    {
        ['|'] = (0, 2),  // up + down
        ['-'] = (1, 3),  // right + left
        ['F'] = (1, 2),  // right + down
        ['7'] = (2, 3),  // down + left
        ['L'] = (0, 1),  // up + right
        ['J'] = (0, 3),  // up + left
    };

    private static readonly Dictionary<char, long> BaseTime = new()
    {
        ['|'] = 2, ['-'] = 3, ['F'] = 5, ['7'] = 7, ['L'] = 11, ['J'] = 13,
    };

    public override string Run(string input)
    {
        var grid = input.Split("\r\n");

        var total = Solve(grid);
        return total.ToString();
    }

    private static long Solve(string[] grid)
    {
        var h = grid.Length;
        var w = grid[0].Length;
        
        var hEdge = new bool?[h, w + 1]; // between (r,c-1) and (r,c)
        var vEdge = new bool?[h + 1, w]; // between (r-1,c) and (r,c)

        bool changed;
        
        for (var r = 0; r < h; r++)
        for (var c = 0; c < w; c++)
        {
            var ch = grid[r][c];
            for (var d = 0; d < 4; d++)
            {
                int nr = r + Dr[d], nc = c + Dc[d];
                if (ch == '#' || !InBounds(nr, nc) || grid[nr][nc] == '#')
                    Set(r, c, d, false);
            }

            if (!Shapes.TryGetValue(ch, out var s)) continue;
            {
                for (var d = 0; d < 4; d++)
                    Set(r, c, d, d == s.a || d == s.b);
            }
        }
        
        do
        {
            changed = false;
            for (var r = 0; r < h; r++)
            for (var c = 0; c < w; c++)
            {
                if (grid[r][c] == '#') continue;
                int on = 0, unknown = 0;
                for (var d = 0; d < 4; d++)
                {
                    var e = Get(r, c, d);
                    if (e == true) on++;
                    else if (e == null) unknown++;
                }

                if (unknown == 0) continue;
                if (on == 2)
                {
                    for (var d = 0; d < 4; d++)
                        if (Get(r, c, d) == null)
                            Set(r, c, d, false);
                }
                else if (on + unknown == 2)
                {
                    for (var d = 0; d < 4; d++)
                        if (Get(r, c, d) == null)
                            Set(r, c, d, true);
                }
            }
        } while (changed);
        
        long total = 0;
        for (var r = 0; r < h; r++)
        {
            for (var c = 0; c < w; c++)
            {
                var ch = grid[r][c];
                if (ch == '.')
                {
                    var dirs = Enumerable.Range(0, 4).Select(d => Get(r, c, d)).ToArray();
                    if (dirs.All(x => x != null))
                    {
                        var set = Enumerable.Range(0, 4).Where(d => dirs[d] == true).ToHashSet();
                        ch = Shapes.First(kv => set.SetEquals([kv.Value.a, kv.Value.b])).Key;
                    }
                }
                
                if (BaseTime.TryGetValue(ch, out var t))
                    total += t * (1L + r + 1000L * c);
            }
            
        }

        return total;

        bool InBounds(int r, int c) => r >= 0 && r < h && c >= 0 && c < w;

        void Set(int r, int c, int d, bool value)
        {
            var cur = Get(r, c, d);
            if (cur == value) return;
            switch (d)
            {
                case 0: vEdge[r, c] = value; break;
                case 2: vEdge[r + 1, c] = value; break;
                case 3: hEdge[r, c] = value; break;
                default: hEdge[r, c + 1] = value; break;
            }

            changed = true;
        }

        bool? Get(int r, int c, int d) => d switch
        {
            0 => vEdge[r, c],
            2 => vEdge[r + 1, c],
            3 => hEdge[r, c],
            _ => hEdge[r, c + 1],
        };
    }
}