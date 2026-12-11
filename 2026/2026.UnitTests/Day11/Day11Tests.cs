using _2026.Days.Day11;
using _2026.Structure;
namespace _2026.UnitTests.Day11;

public class Day11Tests
{
   private Part _part1;
   private Part _part2;
   
   [SetUp]
   public void Setup()
   {
       _part1 = new Day11Part1();
       _part2 = new Day11Part2();
   }
   
   [TestCase("acc = acc + 48 if acc < 460\nacc = 1538 - acc\nacc = 2109 - acc if acc > 1055\nacc = acc + 513" +
             "\nacc = acc + -8 if acc > 1554\nacc = 3937 - acc\nacc = 4773 - acc if acc > 2385\nacc = acc + 1 if acc > 2380" +
             "\nacc = 4765 - acc if acc < 2382\nacc = acc + -1 if acc < 2384\nacc = 4769 - acc if acc < 2385\nacc = acc + -359",
       "3545")]
   public void Part1Tests(string input, string expected)
   {
       var result = _part1.Run(input);
       Assert.That(result, Is.EqualTo(expected));
   }

   [TestCase("acc = acc + 48 if acc < 460\nacc = 1538 - acc\nacc = 2109 - acc if acc > 1055\nacc = acc + 513" +
             "\nacc = acc + -8 if acc > 1554\nacc = 3937 - acc\nacc = 4773 - acc if acc > 2385\nacc = acc + 1 if acc > 2380" +
             "\nacc = 4765 - acc if acc < 2382\nacc = acc + -1 if acc < 2384\nacc = 4769 - acc if acc < 2385\nacc = acc + -359",
       "40")]
   public void Part2Tests(string input, string expected)
   {
       var result = _part2.Run(input);
       Assert.That(result, Is.EqualTo(expected));
   }
}