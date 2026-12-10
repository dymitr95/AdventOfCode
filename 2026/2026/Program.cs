using _2026.Structure;


SolveDay(11);
//SolveAll();


return;

void SolveDay(int dayNumber)
{
    var dayTotalTime = Creator.CreateAndSolve(dayNumber);
    Console.WriteLine($"Day total runtime: {dayTotalTime:F3} ms");
}

void SolveAll()
{
    var totalTime = 0.0;
    var solutionsCount = Directory.GetDirectories("../../../Days").Length;
    for (var i = 1; i <= solutionsCount; i++)
    {
        var dayTotalTime = Creator.CreateAndSolve(i);
        Console.WriteLine($"Day total runtime: {dayTotalTime:F3} ms");
        totalTime += dayTotalTime;
    }
    Console.WriteLine(new string('-', 20));
    Console.WriteLine($"All days total runtime: {totalTime/1000:F3} s");
}