using _2026.Structure;

namespace _2026.Days.Day09;

public class Day9Part2 : Part
{
    private static readonly int[] Dr = [-1, 0, 1, 0];
    private static readonly int[] Dc = [0, 1, 0, -1];

    private static readonly Dictionary<char, (int a, int b)> Shapes = new()
    {
        ['|'] = (0, 2), // up + down
        ['-'] = (1, 3), // right + left
        ['F'] = (1, 2), // right + down
        ['7'] = (2, 3), // down + left
        ['L'] = (0, 1), // up + right
        ['J'] = (0, 3), // up + left
    };

    private static readonly Dictionary<char, long> BaseTime = new()
    {
        ['|'] = 2, ['-'] = 3, ['F'] = 5, ['7'] = 7, ['L'] = 11, ['J'] = 13,
    };

    private static int _h, _w, _traceCount, _onCount;
    private static bool[]? _isTrace;
    private static int[]? _cellEdge;
    private static int[]? _edgeA;
    private static int[]? _edgeB;
    private static sbyte[]? _state;
    private static int[]? _onDeg;
    private static int[]? _unkDeg;
    private static int[]? _partner;
    private static readonly Stack<(int kind, int idx, int old)> Trail = new();
    private static readonly Queue<int> Queue = new();

    public override string Run(string input)
    {
        var grid = input.Split("\r\n");

        var total = Solve(grid);
        return total.ToString();
    }

    private static bool IsShape(char ch) => Shapes.ContainsKey(ch);

    private static bool Connects(char ch, int d) =>
        Shapes.TryGetValue(ch, out var s) && (s.a == d || s.b == d);

    private static char ShapeFromDirs(int d1, int d2)
    {
        foreach (var (ch, s) in Shapes)
            if ((s.a == d1 && s.b == d2) || (s.a == d2 && s.b == d1))
                return ch;
        return '?';
    }

    private static long Solve(string[] grid)
    {
        _h = grid.Length;
        _w = grid[0].Length;
        var n = _h * _w;
        _isTrace = new bool[n];
        _cellEdge = new int[n * 4];
        Array.Fill(_cellEdge, -1);
        var ea = new List<int>();
        var eb = new List<int>();
        _traceCount = 0;
        _onCount = 0;
        Trail.Clear();
        Queue.Clear();

        for (var r = 0; r < _h; r++)
        for (var c = 0; c < _w; c++)
            if (grid[r][c] != '#')
            {
                _isTrace[r * _w + c] = true;
                _traceCount++;
            }

        for (var r = 0; r < _h; r++)
        for (var c = 0; c < _w; c++)
        {
            var v = r * _w + c;
            if (!_isTrace[v]) continue;
            if (c + 1 < _w && _isTrace[v + 1]) AddEdge(v, 1, v + 1, 3);
            if (r + 1 < _h && _isTrace[v + _w]) AddEdge(v, 2, v + _w, 0);
        }

        _edgeA = ea.ToArray();
        _edgeB = eb.ToArray();
        _state = new sbyte[_edgeA.Length];
        Array.Fill(_state, (sbyte)-1);
        _onDeg = new int[n];
        _unkDeg = new int[n];
        _partner = new int[n];
        for (var v = 0; v < n; v++)
        {
            _partner[v] = v;
            for (var d = 0; d < 4; d++)
                if (_cellEdge[v * 4 + d] >= 0)
                    _unkDeg[v]++;
            if (_isTrace[v]) Queue.Enqueue(v);
        }
        
        for (var r = 0; r < _h; r++)
        for (var c = 0; c < _w; c++)
        {
            var ch = grid[r][c];
            if (!IsShape(ch)) continue;
            var v = r * _w + c;
            for (var d = 0; d < 4; d++)
            {
                var want = Connects(ch, d);
                var e = _cellEdge[v * 4 + d];
                if (e < 0)
                {
                    if (want) return 0;
                    continue;
                }

                if (!Set(e, want)) return 0;
            }
        }

        if (_traceCount == 0) return 0;
        if (!Search()) return 0;

        var board = new string[_h];
        for (var r = 0; r < _h; r++)
        {
            var row = new char[_w];
            for (var c = 0; c < _w; c++)
            {
                var v = r * _w + c;
                if (!_isTrace[v])
                {
                    row[c] = '#';
                    continue;
                }

                var dirs = new List<int>();
                for (var d = 0; d < 4; d++)
                {
                    var e = _cellEdge[v * 4 + d];
                    if (e >= 0 && _state[e] == 1) dirs.Add(d);
                }

                row[c] = dirs.Count == 2 ? ShapeFromDirs(dirs[0], dirs[1]) : '?';
            }

            board[r] = new string(row);
        }

        Verify(grid, board);
        return CalculateTime(board);

        void AddEdge(int a, int da, int b, int db)
        {
            var id = ea.Count;
            ea.Add(a);
            eb.Add(b);
            _cellEdge?[a * 4 + da] = id;
            _cellEdge?[b * 4 + db] = id;
        }
    }

    private static long CalculateTime(string[] board)
    {
        long total = 0;
        for (var r = 0; r < board.Length; r++)
        for (var c = 0; c < board[r].Length; c++)
            if (BaseTime.TryGetValue(board[r][c], out var t))
                total += t * (1L + r + 1000L * c);
        return total;
    }

    private static bool Set(int e, bool on)
    {
        var val = (sbyte)(on ? 1 : 0);
        if (_state != null && _state[e] == val) return true;
        if (_state != null && _state[e] != -1) return false;

        int a = _edgeA![e], b = _edgeB![e];
        _state?[e] = val;
        Trail.Push((0, e, 0));
        _unkDeg![a]--;
        _unkDeg[b]--;
        Queue.Enqueue(a);
        Queue.Enqueue(b);
        if (!on) return true;

        _onDeg![a]++;
        _onDeg[b]++;
        _onCount++;
        if (_onDeg[a] > 2 || _onDeg[b] > 2) return false;

        int pa = _partner![a], pb = _partner[b];
        if (pa == b)
            return _onCount == _traceCount;
        
        SetPartner(pa, pb);
        SetPartner(pb, pa);

        if (_onCount + 1 >= _traceCount) return true;
        var between = EdgeBetween(pa, pb);
        return between < 0 || _state![between] != -1 || Set(between, false);
    }

    private static void SetPartner(int v, int p)
    {
        Trail.Push((1, v, _partner![v]));
        _partner[v] = p;
    }

    private static int EdgeBetween(int u, int v)
    {
        for (var d = 0; d < 4; d++)
        {
            var e = _cellEdge![u * 4 + d];
            if (e >= 0 && (_edgeA![e] == v || _edgeB![e] == v)) return e;
        }

        return -1;
    }

    private static void Undo(int mark)
    {
        while (Trail.Count > mark)
        {
            var (kind, idx, old) = Trail.Pop();
            if (kind == 1)
            {
                _partner?[idx] = old;
                continue;
            }

            int a = _edgeA![idx], b = _edgeB![idx];
            if (_state![idx] == 1)
            {
                _onDeg![a]--;
                _onDeg[b]--;
                _onCount--;
            }

            _unkDeg![a]++;
            _unkDeg[b]++;
            _state[idx] = -1;
        }
    }

    private static bool Propagate()
    {
        while (Queue.Count > 0)
        {
            var v = Queue.Dequeue();
            int on = _onDeg![v], unk = _unkDeg![v];
            if (on > 2 || on + unk < 2)
            {
                Queue.Clear();
                return false;
            }

            if (unk == 0 || (on < 2 && on + unk > 2)) continue;
            var value = on < 2;
            for (var d = 0; d < 4; d++)
            {
                var e = _cellEdge![v * 4 + d];
                if (e < 0 || _state![e] != -1 || Set(e, value)) continue;
                Queue.Clear();
                return false;
            }
        }

        return true;
    }

    private static int _scanStart;

    private static bool Search()
    {
        if (!Propagate()) return false;
        if (_onCount == _traceCount) return true;
        
        int n = _h * _w, best = -1, bestScore = int.MaxValue;
        for (var i = 0; i < n; i++)
        {
            var v = (_scanStart + i) % n;
            if (!_isTrace![v] || _unkDeg![v] == 0) continue;
            var score = (_onDeg![v] == 1 ? 0 : 10) + _unkDeg[v];
            if (score >= bestScore) continue;
            bestScore = score;
            best = v;
            if (score <= 2) break;
        }

        if (best < 0) return false;
        _scanStart = best;

        var edge = -1;
        for (var d = 0; d < 4 && edge < 0; d++)
        {
            var e = _cellEdge![best * 4 + d];
            if (e >= 0 && _state![e] == -1) edge = e;
        }

        foreach (var guess in new[] { true, false })
        {
            var mark = Trail.Count;
            if (Set(edge, guess) && Search()) return true;
            Queue.Clear();
            Undo(mark);
        }

        return false;
    }

    private static void Verify(string[] grid, string[] board)
    {
        int start = -1, total = 0;
        for (var r = 0; r < _h; r++)
        for (var c = 0; c < _w; c++)
        {
            var g = grid[r][c];
            if (g == '#')
            {
                continue;
            }
            
            total++;
            if (start < 0) start = r * _w + c;
        }

        int prev = -1, cur = start, steps = 0;
        do
        {
            var tile = board[cur / _w][cur % _w];
            var next = -1;
            for (var d = 0; d < 4; d++)
            {
                if (!Connects(tile, d)) continue;
                int nr = cur / _w + Dr[d], nc = cur % _w + Dc[d];
                var nv = nr * _w + nc;
                if (nv != prev && next < 0) next = nv;
            }

            prev = cur;
            cur = next;
            steps++;
        } while (cur != start && steps <= total);
    }
}