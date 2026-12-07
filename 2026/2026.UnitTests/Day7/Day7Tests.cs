using _2026.Days.Day07;
using _2026.Structure;
namespace _2026.UnitTests.Day7;

public class Day7Tests
{
   private Part _part1;
   private Part _part2;
   
   [SetUp]
   public void Setup()
   {
       _part1 = new Day7Part1();
       _part2 = new Day7Part2();
   }
   
   [TestCase("A is at 10606,13707\r\nB is +17,-161 from A\r\nC is -91,+60 from D\r\nE is at 10379,13888\r\nG is +0,-0 from H\r\nSHOVEL is between F and C\r\nF is at 9960,13817\r\nD is between E and B", "10185,13797")]
   public void Part1Tests(string input, string expected)
   {
       var result = _part1.Run(input);
       Assert.That(result, Is.EqualTo(expected));
   }
}