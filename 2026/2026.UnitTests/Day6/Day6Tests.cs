using _2026.Days.Day06;
using _2026.Structure;

namespace _2026.UnitTests.Day6;

public class Day6Tests
{
    private Part _part1;
    
    [SetUp]
    public void Setup()
    {
        _part1 = new Day6Part1();
    }

    [TestCase("7-8\r\n6-9,8\r\n1-4,6\r\n5-7,6,2\r\n9-2,4\r\n3-1\r\n8-3", "6")]
    public void Part1Tests(string input, string expected)
    {
        var result = _part1.Run(input);
        Assert.That(result, Is.EqualTo(expected));
    }
}