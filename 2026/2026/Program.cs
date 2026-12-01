using _2026.Days.Day01;
using _2026.Structure;

var totalTime = 0.0;
double dayTotalTime;

//DAY 1
var day1 = new Day<long, long>(1, new Day1Part1(), new Day1Part2());
dayTotalTime = day1.Solve();
Console.WriteLine($"Day total runtime: {dayTotalTime:F3} ms");
totalTime += dayTotalTime;

Console.WriteLine(new string('-', 20));
Console.WriteLine($"All days total runtime: {totalTime:F3} ms");