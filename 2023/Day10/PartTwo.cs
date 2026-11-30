namespace Day10;

public class PartTwo
{
    static readonly Dictionary<char, (int, int)[]> Dirs = new()
    {
        ['|'] = new[] { (-1, 0), (1, 0) },
        ['-'] = new[] { (0, -1), (0, 1) },
        ['L'] = new[] { (-1, 0), (0, 1) },
        ['J'] = new[] { (-1, 0), (0, -1) },
        ['7'] = new[] { (1, 0), (0, -1) },
        ['F'] = new[] { (1, 0), (0, 1) },
    };


    public int Run(string input)
    {
        var grid = input.Split("\r\n");
        int H = grid.Length;
        int W = grid[0].Length;

        var map = new char[H, W];
        int sr = 0, sc = 0;

        for (int r = 0; r < H; r++)
        for (int c = 0; c < W; c++)
        {
            map[r, c] = grid[r][c];
            if (map[r, c] == 'S')
            {
                sr = r;
                sc = c;
            }
        }

        // Determine S shape
        var connects = new List<(int, int)>();
        foreach (var (dr, dc) in new[] { (-1,0),(1,0),(0,-1),(0,1) })
        {
            int nr = sr + dr, nc = sc + dc;
            if (nr < 0 || nc < 0 || nr >= H || nc >= W) continue;
            if (!Dirs.ContainsKey(map[nr, nc])) continue;

            foreach (var (r2, c2) in Dirs[map[nr, nc]])
                if (nr + r2 == sr && nc + c2 == sc)
                    connects.Add((dr, dc));
        }

        map[sr, sc] = GetPipe(connects);

        // Trace loop
        var loop = new HashSet<(int, int)>();
        int cr = sr, cc = sc;
        int pr = -1, pc = -1;

        while (true)
        {
            loop.Add((cr, cc));
            foreach (var (dr, dc) in Dirs[map[cr, cc]])
            {
                int nr = cr + dr, nc = cc + dc;
                if (nr == pr && nc == pc) continue;
                if (!Dirs.ContainsKey(map[nr, nc])) continue;

                pr = cr; pc = cc;
                cr = nr; cc = nc;
                break;
            }
            if (cr == sr && cc == sc) break;
        }

        // Flood fill outside
        bool[,] outside = new bool[H, W];
        var q = new Queue<(int, int)>();

        for (int r = 0; r < H; r++)
        {
            Enqueue(r, 0);
            Enqueue(r, W - 1);
        }
        for (int c = 0; c < W; c++)
        {
            Enqueue(0, c);
            Enqueue(H - 1, c);
        }

        void Enqueue(int r, int c)
        {
            if (outside[r, c] || loop.Contains((r, c))) return;
            outside[r, c] = true;
            q.Enqueue((r, c));
        }

        while (q.Count > 0)
        {
            var (r, c) = q.Dequeue();
            foreach (var (dr, dc) in new[] { (-1,0),(1,0),(0,-1),(0,1) })
            {
                int nr = r + dr, nc = c + dc;
                if (nr < 0 || nc < 0 || nr >= H || nc >= W) continue;
                if (outside[nr, nc] || loop.Contains((nr, nc))) continue;
                outside[nr, nc] = true;
                q.Enqueue((nr, nc));
            }
        }

        // Count enclosed tiles
        int enclosed = 0;
        for (int r = 0; r < H; r++)
        for (int c = 0; c < W; c++)
            if (!outside[r, c] && !loop.Contains((r, c)))
                enclosed++;

        return enclosed;
    }
    static char GetPipe(List<(int, int)> dirs)
    {
        dirs.Sort();
        return dirs switch
        {
            var d when d.Contains((-1,0)) && d.Contains((1,0)) => '|',
            var d when d.Contains((0,-1)) && d.Contains((0,1)) => '-',
            var d when d.Contains((-1,0)) && d.Contains((0,1)) => 'L',
            var d when d.Contains((-1,0)) && d.Contains((0,-1)) => 'J',
            var d when d.Contains((1,0)) && d.Contains((0,-1)) => '7',
            var d when d.Contains((1,0)) && d.Contains((0,1)) => 'F',
            _ => throw new Exception("Invalid S")
        };
    }
}