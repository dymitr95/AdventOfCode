using _2026.Days.Day04;
using _2026.Structure;

namespace _2026.UnitTests.Day4;

public class Day4Tests
{
    private Part _part1;
    private Part _part2;
    
    [SetUp]
    public void Setup()
    {
        _part1 = new Day4Part1();
        _part2 = new Day4Part2();
    }

    [TestCase("rgbrgbrgbr", "3")]
    [TestCase("?rv", "2")]
    [TestCase("o??v???y", "5")]
    [TestCase("??bg?v??", "4")]
    [TestCase("??b?????", "1")]
    [TestCase("???", "1")]
    public void Part1Tests(string input, string expected)
    {
        var result = _part1.Run(input);
        Assert.That(result, Is.EqualTo(expected));
    }
    
    [TestCase("rro??\r\n?g\r\n?g???\r\n??r?????\r\n??g?\r\n??\r\nyy?v?o\r\n???v\r\nb?g??\r\n?y??v?or\r\n????r?o\r\n??\r\n?????\r\n?r??v?r", "16")]
    public void Part2Tests(string input, string expected)
    {
        var result = _part2.Run(input);
        Assert.That(result, Is.EqualTo(expected));
    }
}