using _2026.Days.Day03;
using _2026.Structure;

namespace _2026.UnitTests.Day3;

public class Day3Tests
{
    private Part _part1;
    private Part _part2;
    
    [SetUp]
    public void Setup()
    {
        _part1 = new Day3Part1();
        _part2 = new Day3Part2();
    }

    [TestCase("#.###\r\n.##.#\r\n##.##\r\n.#.#.\r\n.##.#", "1")]
    [TestCase("#...#..\r\n.......\r\n..#...#\r\n.......\r\n#...#..\r\n.......\r\n..#...#", "2")]
    [TestCase("#####\r\n#####\r\n#####\r\n#####\r\n#####", "30")]
    public void Part1Tests(string input, string expected)
    {
        var result = _part1.Run(input);
        Assert.That(result, Is.EqualTo(expected));
    }
    
    [TestCase("#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######", "196")]
    public void Part2Tests(string input, string expected)
    {
        var result = _part2.Run(input);
        Assert.That(result, Is.EqualTo(expected));
    }
}