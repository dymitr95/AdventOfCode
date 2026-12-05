namespace _2026.Structure;

public class Day
{
    private Part PartOne { get; set; }
    private Part? PartTwo { get; set; }
    private string InputPath { get; set; }
    
    public Day(int dayNumber, Part partOne, Part? partTwo = null)
    {
        Console.WriteLine(new string('-', 20));
        Console.WriteLine($"> Day {dayNumber} <");
        InputPath = $"../../../Inputs/day{dayNumber}.txt";
        PartOne = partOne;
        PartTwo = partTwo;
    }
    
    public double Solve()
    {
        var totalTime = 0.0;
        var solver = new Solver(InputPath);
        totalTime += solver.RunPartOne(PartOne);

        if (PartTwo == null)
        {
            return totalTime;
        }
        
        totalTime += solver.RunPartTwo(PartTwo);
        return totalTime;
    }
}