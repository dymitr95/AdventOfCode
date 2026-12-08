using System.Text;
using _2026.Structure;
namespace _2026.Days.Day08;

public class Day8Part2 : Part
{
    public override string Run(string input)
    {
        var inputSplit = input.Split("\r\n");
        var seed = inputSplit[0].Split(' ')[1];
        var start = long.Parse(inputSplit[1].Split(' ')[2]) + 100000000000000;
        var lenght = int.Parse(inputSplit[2].Split(' ')[2]);

        var password = new StringBuilder();
        for (var i = 0; i < lenght; i++)
            password.Append(GetLetterAtPosition(seed, start + i));

        return password.ToString();
    }
    
    private static char GetLetterAtPosition(string seed, long position)
    {
        while (position > seed.Length)
        {
            long length = seed.Length;
            long n = 0;
            while (length < position)
            {
                n++;
                length += n;
            }

            var lengthBefore = length - n;
            var k = position - lengthBefore;
            position = 2 * n - k;
        }

        return seed[(int)(position - 1)];
    }
}