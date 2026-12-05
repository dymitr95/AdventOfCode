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
   
   [TestCase("", "")]
   public void Part1Tests(string input, string expected)
   {
       var result = _part1.Run(input);
       Assert.That(result, Is.EqualTo(expected));
   }

   [TestCase("", "")]
   public void Part2Tests(string input, string expected)
   {
       var result = _part2.Run(input);
       Assert.That(result, Is.EqualTo(expected));
   }
}