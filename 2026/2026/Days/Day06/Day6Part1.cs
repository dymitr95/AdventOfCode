using _2026.Structure;

namespace _2026.Days.Day06;

public class Day6Part1 : Part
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

        var centerLightId = lightsMap[sideLength / 2][sideLength / 2];

        return centerLightId.ToString();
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
}