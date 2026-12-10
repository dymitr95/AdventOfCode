using System.Numerics;
using _2026.Structure;
namespace _2026.Days.Day10;

public class Day10Part2 : Part
{
    public override string Run(string input)
    {
        var text = input.Replace("\r", "");

        var regions = SplitRegions(text);
        var result = regions.Aggregate(BigInteger.One, (current, t) => current * SolveBroadcast(t));
        
        return result.ToString();
    }

    private static long SolveBroadcast(string[] grid)
    {
        var h = grid.Length;
        var w = grid.Max(r => r.Length);
        var cells = h * w;
        var open = new bool[cells];
        var shelter = new bool[cells];
        var start = new List<int>();
        for (var r = 0; r < h; r++)
            for (var c = 0; c < w; c++)
            {
                var ch = c < grid[r].Length ? grid[r][c] : '#';
                var id = r * w + c;
                open[id] = ch != '#';
                shelter[id] = ch == 'S';
                if (ch == '@') start.Add(id);
            }

        var n = start.Count;
        if (n == 0) return 0;
        
        int[] dr = [-1, 1, 0, 0], dc = [0, 0, -1, 1];
        var next = new int[4, cells];
        for (var id = 0; id < cells; id++)
        {
            int r = id / w, c = id % w;
            for (var d = 0; d < 4; d++)
            {
                int nr = r + dr[d], nc = c + dc[d];
                next[d, id] = (open[id] && nr >= 0 && nc >= 0 && nr < h && nc < w && open[nr * w + nc])
                    ? nr * w + nc : -1;
            }
        }
        
        var toShelter = Enumerable.Repeat(int.MaxValue, cells).ToArray();
        var bq = new Queue<int>();
        for (var id = 0; id < cells; id++)
            if (shelter[id]) { toShelter[id] = 0; bq.Enqueue(id); }
        while (bq.Count > 0)
        {
            var cur = bq.Dequeue();
            for (var d = 0; d < 4; d++)
            {
                var nb = next[d, cur];
                if (nb < 0 || toShelter[nb] != int.MaxValue) continue;
                toShelter[nb] = toShelter[cur] + 1; bq.Enqueue(nb);
            }
        }
        
        var bits = 1;
        while ((1 << bits) < cells) bits++;
        var packed = bits * n <= 64;
        Func<int[], object> key = packed
            ? pos =>
            {
                return pos.Aggregate<int, ulong>(0, (current, p) => (current << bits) | (uint)p);
            }
            : (pos => string.Join(",", pos));


        var s0 = start.OrderBy(x => x).ToArray();
        var gScore = new Dictionary<object, int> { [key(s0)] = 0 };
        
        var buckets = new List<List<Entry>?>();

        Push(s0, 0);

        var occupied = new bool[cells];
        var order = new int[n];
        var moved = new int[n];

        for (var f = 0; f < buckets.Count; f++)
        {
            var bucket = buckets[f];
            for (var bi = 0; bi < bucket!.Count; bi++)
            {
                var pos = bucket[bi].Pos; int g = bucket[bi].G;
                if (gScore[key(pos)] != g) continue;

                var done = pos.All(p => shelter[p]);
                if (done) return g;

                foreach (var p in pos) occupied[p] = true;
                for (var d = 0; d < 4; d++)
                {
                    for (var i = 0; i < n; i++) order[i] = i;
                    var sign = d is 0 or 2 ? 1 : -1;
                    Array.Sort(order, (a, b) => sign * pos[a].CompareTo(pos[b]));

                    var newOcc = new HashSet<int>();
                    var any = false;
                    foreach (var i in order)
                    {
                        var target = next[d, pos[i]];
                        if (target < 0 || newOcc.Contains(target) || (occupied[target] && !Vacated(target, pos, moved, order, i)))
                            moved[i] = pos[i];
                        else { moved[i] = target; any = true; }
                        newOcc.Add(moved[i]);
                    }
                    if (!any) continue;

                    var np = (int[])moved.Clone();
                    Array.Sort(np);
                    var k = key(np);
                    var ng = g + 1;
                    if (gScore.TryGetValue(k, out var old) && ng >= old) continue;
                    gScore[k] = ng;
                    Push(np, ng);
                }
                foreach (var p in pos) occupied[p] = false;
            }
            buckets[f] = null;
        }

        return 0;

        void Push(int[] pos, int g)
        {
            var f = g + Heuristic(pos);
            while (buckets.Count <= f) buckets.Add([]);
            buckets[f]!.Add(new Entry { Pos = pos, G = g });
        }

        int Heuristic(int[] pos)
        {
            return pos.Select(p => toShelter[p]).Prepend(0).Max();
        }
    }

    private static bool Vacated(int cell, int[] pos, int[] moved, int[] order, int current)
    {
        foreach (var j in order)
        {
            if (j == current) return false;
            if (pos[j] == cell) return moved[j] != cell;
        }
        return false;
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
    
    private struct Entry { public int[] Pos; public int G; }
}