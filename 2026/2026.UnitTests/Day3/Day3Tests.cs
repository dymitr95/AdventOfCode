using _2026.Days.Day03;

namespace _2026.UnitTests.Day3;

public class Day3Tests
{
    private Day3Part1 _day3Part1;
    private Day3Part2 _day3Part2;
    
    [SetUp]
    public void Setup()
    {
        _day3Part1 = new Day3Part1();
        _day3Part2 = new Day3Part2();
    }

    [TestCase("#.###\r\n.##.#\r\n##.##\r\n.#.#.\r\n.##.#", 1)]
    [TestCase("#...#..\r\n.......\r\n..#...#\r\n.......\r\n#...#..\r\n.......\r\n..#...#", 2)]
    [TestCase("#####\r\n#####\r\n#####\r\n#####\r\n#####", 30)]
    public void Part1Tests(string input, int expected)
    {
        var result = _day3Part1.Run(input);
        Assert.That(result, Is.EqualTo(expected));
    }
    
    [TestCase("#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######", 196)]
    public void Part2Tests(string input, int expected)
    {
        var result = _day3Part2.Run(input);
        Assert.That(result, Is.EqualTo(expected));
    }
}