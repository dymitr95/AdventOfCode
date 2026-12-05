using System.Diagnostics;

namespace _2026.Structure;

public class Solver(string inputPath)
{
    private string Input { get; } = GetInput(inputPath);

    public double RunPartOne(Part partOne)
    {
        var stopwatch = Stopwatch.StartNew();
        Console.WriteLine($"First result: {partOne.Run(Input)}");
        stopwatch.Stop();
        Console.WriteLine($"Runtime: {stopwatch.Elapsed.TotalMilliseconds:F3} ms");
        return stopwatch.Elapsed.TotalMilliseconds;
    }

    public double RunPartTwo(Part partTwo)
    {
        var stopwatch = Stopwatch.StartNew();
        Console.WriteLine($"Second result: {partTwo.Run(Input)}");
        stopwatch.Stop();
        Console.WriteLine($"Runtime: {stopwatch.Elapsed.TotalMilliseconds:F3} ms");
        return stopwatch.Elapsed.TotalMilliseconds;
    }

    private static string GetInput(string inputPath)
    {
        using var reader = new StreamReader(inputPath);
        var dataString = reader.ReadToEnd();
        reader.Close();
        return dataString;
    }
}