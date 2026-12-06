namespace _2026.Days.Day06;

public class Light(int id)
{
    public int Id { get; set; } = id;

    private HashSet<int> ConnectedLights { get; set; } = [];

    public void ConnectLight(int lightId)
    {
        ConnectedLights.Add(lightId);
    }

    public HashSet<int> GetConnectedLights()
    {
        return ConnectedLights;
    }

    public int ConnectionsCount()
    {
        return ConnectedLights.Count;
    }

    public bool HaveAllConnections(int[] lights)
    {
        return lights.All(light => ConnectedLights.Contains(light));
    }
}