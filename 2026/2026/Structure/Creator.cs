namespace _2026.Structure;

public static class Creator
{
    public static double CreateAndSolve(int dayNumber)
    {
        var part1 = (Part)GetPart(dayNumber, 1)!;
        var part2 = (Part)GetPart(dayNumber, 2)!;
        var day = new Day(dayNumber, part1, part2);
        return day.Solve();
    }

    private static object? GetPart(int dayNumber, int partNumber)
    {
        var type = AppDomain.CurrentDomain.GetAssemblies().First(a => a.FullName!.Contains("2026")).GetTypes().First(t => t.Name == $"Day{dayNumber}Part{partNumber}");
        return Activator.CreateInstance(type);
    }
}