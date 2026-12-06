using _2026.Structure;

namespace _2026.Days.Day06;

public class Day6Part2 : Part
{
    public override string Run(string input)
    {
        var lights = ProcessInput(input);

        var groupedLights = lights.GroupBy(l => l.ConnectionsCount()).ToList();

        var corners = groupedLights.Where(g => g.Key == 2).ToList()[0].ToList();
        var perimeter = groupedLights.Where(g => g.Key == 3).ToList()[0].ToList();
        var internalLights = groupedLights.Where(g => g.Key == 4).ToList()[0].ToList();

        var sideLength = perimeter.Count / 4 + 2;
        var lightsMap = new int[sideLength][];
        for (var i = 0; i < lightsMap.Length; i++)
        {
            lightsMap[i] = new int[sideLength];
        }

        lightsMap[0][0] = corners[0].Id;
        corners.RemoveAt(0);

        for (var i = 0; i < lightsMap.Length; i++)
        {
            lightsMap = FillRow(lightsMap, perimeter, corners, internalLights, i);
        }

        var targetCoords = new Dictionary<int, (int, int)>
        {
            { 1, (47, 30) },
            { 2, (29, 59) },
            { 3, (56, 35) }
        };

        var maps = new List<int[][]>();

        var nextMap = DeepCopy(lightsMap);

        for (var i = 0; i < 4; i++)
        {
            var actualMap = DeepCopy(nextMap);
            maps.Add(actualMap);
            var transposedMap = DeepCopy(actualMap);
            TransposeMap(transposedMap);
            maps.Add(transposedMap);
            nextMap = DeepCopy(actualMap);
            ReverseMap(nextMap);
        }

        var result = "";

        foreach (var map in maps)
        {
            var coords = IsMapInCorrectRotation(targetCoords, 2026, map);
            if (coords == (-1, -1)) continue;
            result = $"{coords.Item1},{coords.Item2}";
            break;
        }

        return result;
    }

    private static HashSet<Light> ProcessInput(string input)
    {
        var connectionsInput = input.Split("\r\n");
        var lights = new HashSet<Light>();

        foreach (var connection in connectionsInput)
        {
            var connections = connection.Split(',');
            var firstConnection = connections[0].Split('-');

            var firstLightId = int.Parse(firstConnection[0]);
            var firstConnectionId = int.Parse(firstConnection[1]);
            var light = lights.FirstOrDefault(l => l.Id == firstLightId);

            if (light == null)
            {
                light = new Light(firstLightId);
                lights.Add(light);
            }

            lights = ProcessConnection(lights, light, firstConnectionId);

            for (var i = 1; i < connections.Length; i++)
            {
                lights = ProcessConnection(lights, light, int.Parse(connections[i]));
            }
        }

        return lights;
    }

    private static HashSet<Light> ProcessConnection(HashSet<Light> lights, Light light, int lightId)
    {
        light.ConnectLight(lightId);
        var connectedLight = lights.FirstOrDefault(l => l.Id == lightId);
        if (connectedLight == null)
        {
            connectedLight = new Light(lightId);
            lights.Add(connectedLight);
        }

        connectedLight.ConnectLight(light.Id);
        return lights;
    }

    private static int[][] FillRow(int[][] map, List<Light> perimeter, List<Light> corners, List<Light> internalLights,
        int row)
    {
        var startIndex = row == 0 ? 1 : 0;

        for (var i = startIndex; i < map[row].Length; i++)
        {
            if (i == map.Length - 1 && (row == 0 || row == map.Length - 1))
            {
                var cornerLight = corners.First(l => l.GetConnectedLights().Contains(map[row][i - 1]));
                map[row][i] = cornerLight.Id;
                corners.Remove(cornerLight);
                break;
            }

            if (i == 0 && row == map.Length - 1)
            {
                var cornerLight = corners.First(l => l.GetConnectedLights().Contains(map[row - 1][i]));
                map[row][i] = cornerLight.Id;
                corners.Remove(cornerLight);
                continue;
            }

            if (i == 0 || i == map[row].Length - 1)
            {
                var perimeterLight = perimeter.First(l => l.GetConnectedLights().Contains(map[row - 1][i]));
                map[row][i] = perimeterLight.Id;
                perimeter.Remove(perimeterLight);
                continue;
            }

            if (row == 0 || row == map.Length - 1)
            {
                var perimeterLight = perimeter.First(l => l.GetConnectedLights().Contains(map[row][i - 1]));
                map[row][i] = perimeterLight.Id;
                perimeter.Remove(perimeterLight);
                continue;
            }

            var internalLight = internalLights.First(l => l.HaveAllConnections([map[row][i - 1], map[row - 1][i]]));
            map[row][i] = internalLight.Id;
            internalLights.Remove(internalLight);
        }

        return map;
    }

    private static void ReverseMap(int[][] map)
    {
        for (var i = 0; i < map.Length / 2; i++)
        {
            for (var j = i; j < map.Length - i - 1; j++)
            {
                var temp = map[i][j];
                map[i][j] = map[map.Length - 1 - j][i];
                map[map.Length - 1 - j][i] = map[map.Length - 1 - i][map.Length - 1 - j];
                map[map.Length - 1 - i][map.Length - 1 - j] = map[j][map.Length - 1 - i];
                map[j][map.Length - 1 - i] = temp;
            }
        }
    }

    private static void TransposeMap(int[][] map)
    {
        for (var i = 0; i < map.Length; i++)
        {
            for (var j = i + 1; j < map[i].Length; j++)
            {
                (map[i][j], map[j][i]) = (map[j][i], map[i][j]);
            }
        }
    }

    private static (int, int) IsMapInCorrectRotation(Dictionary<int, (int, int)> targetCoords, int targetLight,
        int[][] map)
    {
        var currentCoords = new Dictionary<int, (int, int)>();

        for (var i = 0; i < map.Length; i++)
        {
            for (var j = 0; j < map[i].Length; j++)
            {
                if (map[i][j] == 1 || map[i][j] == 2 || map[i][j] == 3 || map[i][j] == targetLight)
                {
                    currentCoords.Add(map[i][j], (i, j));
                }
            }
        }

        var (dx, dy) = (targetCoords[1].Item1 - currentCoords[1].Item1, targetCoords[1].Item2 - currentCoords[1].Item2);

        foreach (var key in currentCoords.Keys)
        {
            currentCoords[key] = (currentCoords[key].Item1 + dx, currentCoords[key].Item2 + dy);
            if (key != targetLight && currentCoords[key] != targetCoords[key])
            {
                return (-1, -1);
            }
        }

        return currentCoords[targetLight];
    }

    private static int[][] DeepCopy(int[][] map)
    {
        var newMap = new int[map.Length][];
        for (var i = 0; i < map.Length; i++)
        {
            newMap[i] = new int[map[i].Length];
            for (var j = 0; j < map[i].Length; j++)
            {
                newMap[i][j] = map[i][j];
            }
        }

        return newMap;
    }
}