using _2026.Days.Day02;

namespace _2026.UnitTests.Day2;

public class Day2Tests
{
    private Day2Part1 _day2Part1;
    private Day2Part2 _day2Part2;
    
    [SetUp]
    public void Setup()
    {
        _day2Part1 = new Day2Part1();
        _day2Part2 = new Day2Part2();
    }

    [TestCase("roygbv", "11")]
    [TestCase("vbgyor", "30")]
    [TestCase("vvvvvv", "35")]
    public void Part1Tests(string input, string expected)
    {
        var result = _day2Part1.Run(input);
        Assert.That(result, Is.EqualTo(expected));
    }
    
    [TestCase("rrbbyy", "32")]
    [TestCase("vrvbvg", "33")]
    [TestCase("groovyyoyo", "55")]
    public void Part2Tests(string input, string expected)
    {
        var result = _day2Part2.Run(input);
        Assert.That(result, Is.EqualTo(expected));
    }
}