using _2026.Days.Day08;
using _2026.Structure;
namespace _2026.UnitTests.Day8;

public class Day8Tests
{
   private Part _part1;
   private Part _part2;
   
   [SetUp]
   public void Setup()
   {
       _part1 = new Day8Part1();
       _part2 = new Day8Part2();
   }
   
   [TestCase("Seed: abcde\r\nPassword start: 60\r\nPassword length: 8", "dceacbed")]
   public void Part1Tests(string input, string expected)
   {
       var result = _part1.Run(input);
       Assert.That(result, Is.EqualTo(expected));
   }

   [TestCase("Seed: abcde\r\nPassword start: 60\r\nPassword length: 8", "edebcaac")]
   public void Part2Tests(string input, string expected)
   {
       var result = _part2.Run(input);
       Assert.That(result, Is.EqualTo(expected));
   }
}