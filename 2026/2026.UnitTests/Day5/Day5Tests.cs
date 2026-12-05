using _2026.Days.Day05;
using _2026.Structure;

namespace _2026.UnitTests.Day5;

public class Day5Tests
{
    private Part _part1;
    private Part _part2;
    
    [SetUp]
    public void Setup()
    {
        _part1 = new Day5Part1();
        _part2 = new Day5Part2();
    }

    [TestCase("[9] [*9] [/2] [1->9] [oct] [bksp]", "4268")]
    public void Part1Tests(string input, string expected)
    {
        var result = _part1.Run(input);
        Assert.That(result, Is.EqualTo(expected));
    }
    
    [TestCase("[9] [*9] [/2] [1->9] [oct] [bksp]", "35332647")]
    public void Part2Tests(string input, string expected)
    {
        var result = _part2.Run(input);
        Assert.That(result, Is.EqualTo(expected));
    }
}