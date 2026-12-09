using _2026.Days.Day09;
using _2026.Structure;
namespace _2026.UnitTests.Day9;

public class Day9Tests
{
   private Part _part1;
   private Part _part2;
   
   [SetUp]
   public void Setup()
   {
       _part1 = new Day9Part1();
       _part2 = new Day9Part2();
   }
   
   [TestCase("...#..\r\n......\r\nF...F.\r\nL..7..\r\n......\r\n...#..", "290521")]
   [TestCase("..........\r\n.|.F..|...\r\n..|....-..\r\n...L.F-..J\r\nL...#...-.\r\n.....-...|\r\n..7#L..|..\r\n|.........\r\n..||..-.-.\r\n..........", "1853455")]
   public void Part1Tests(string input, string expected)
   {
       var result = _part1.Run(input);
       Assert.That(result, Is.EqualTo(expected));
   }

   [TestCase("F-7#F7\r\nL.....\r\nF..JF.\r\nL..7..\r\nF.....\r\nL-J#LJ", "662985")]
   [TestCase("..........\r\n.|.F..|...\r\n..|....-..\r\n...L.F-..J\r\nL...#...-.\r\n.....-...|\r\n..7#L..|..\r\n|.........\r\n..||..-.-.\r\n..........", "2663193")]
   public void Part2Tests(string input, string expected)
   {
       var result = _part2.Run(input);
       Assert.That(result, Is.EqualTo(expected));
   }
}