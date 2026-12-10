using System.Numerics;
using _2026.Structure;
namespace _2026.Days.Day10;

public class Day10Part1 : Part
{
    private const long Inf = long.MaxValue / 4;

    public override string Run(string input)
    {
        var text = input.Replace("\r", "");

        var regions = SplitRegions(text);
        var result = regions.Aggregate(BigInteger.One, (current, t) => current * SolveRegion(t));

        return result.ToString();
    }

    private static List<string[]> SplitRegions(string text)
    {
        var regions = new List<string[]>();
        var current = new List<string>();
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.TrimEnd();
            if (line.Length == 0)
            {
                if (current.Count <= 0) continue;
                regions.Add(current.ToArray()); current.Clear();
            }
            else current.Add(line);
        }
        if (current.Count > 0) regions.Add(current.ToArray());
        return regions;
    }

    private static long SolveRegion(string[] grid)
    {
        var h = grid.Length;
        var w = grid.Max(r => r.Length);

        var robots = new List<(int r, int c)>();
        var shelterIndex = new Dictionary<(int, int), int>();
        for (var r = 0; r < h; r++)
            for (var c = 0; c < w; c++)
            {
                var ch = At(r, c);
                switch (ch)
                {
                    case '@':
                        robots.Add((r, c));
                        break;
                    case 'S':
                        shelterIndex[(r, c)] = shelterIndex.Count;
                        break;
                }
            }

        int n = robots.Count, m = shelterIndex.Count;
        if (n == 0) return 0;
        
        var cost = new long[n, m];
        int[] dr = [-1, 1, 0, 0], dc = [0, 0, -1, 1];
        for (var i = 0; i < n; i++)
        {
            for (var j = 0; j < m; j++) cost[i, j] = Inf;
            var dist = new int[h, w];
            for (var r = 0; r < h; r++) for (var c = 0; c < w; c++) dist[r, c] = -1;

            var q = new Queue<(int r, int c)>();
            dist[robots[i].r, robots[i].c] = 0;
            q.Enqueue(robots[i]);
            while (q.Count > 0)
            {
                var (r, c) = q.Dequeue();
                if (shelterIndex.TryGetValue((r, c), out var s)) cost[i, s] = dist[r, c];
                for (var d = 0; d < 4; d++)
                {
                    int nr = r + dr[d], nc = c + dc[d];
                    if (nr < 0 || nc < 0 || nr >= h || nc >= w) continue;
                    if (At(nr, nc) == '#' || dist[nr, nc] >= 0) continue;
                    dist[nr, nc] = dist[r, c] + 1;
                    q.Enqueue((nr, nc));
                }
            }
        }
        
        return Hungarian(cost, n, m);

        char At(int r, int c) => c < grid[r].Length ? grid[r][c] : '#';
    }
    
    private static long Hungarian(long[,] a, int n, int m)
    {
        var u = new long[n + 1];
        var v = new long[m + 1];
        var p = new int[m + 1];
        var way = new int[m + 1];

        for (var i = 1; i <= n; i++)
        {
            p[0] = i;
            var j0 = 0;
            var minV = Enumerable.Repeat(Inf, m + 1).ToArray();
            var used = new bool[m + 1];
            do
            {
                used[j0] = true;
                int i0 = p[j0], j1 = 0;
                var delta = Inf;
                for (var j = 1; j <= m; j++)
                {
                    if (used[j]) continue;
                    var cur = a[i0 - 1, j - 1] - u[i0] - v[j];
                    if (cur < minV[j]) { minV[j] = cur; way[j] = j0; }

                    if (minV[j] >= delta) continue;
                    delta = minV[j]; j1 = j;
                }
                if (j1 == 0) return Inf;
                for (var j = 0; j <= m; j++)
                {
                    if (used[j]) { u[p[j]] += delta; v[j] -= delta; }
                    else minV[j] -= delta;
                }
                j0 = j1;
            } while (p[j0] != 0);

            do { var j1 = way[j0]; p[j0] = p[j1]; j0 = j1; } while (j0 != 0);
        }

        long total = 0;
        for (var j = 1; j <= m; j++)
            if (p[j] != 0) total += a[p[j] - 1, j - 1];
        return total;
    }
}