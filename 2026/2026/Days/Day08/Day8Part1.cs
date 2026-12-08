using _2026.Structure;
namespace _2026.Days.Day08;

public class Day8Part1 : Part
{
    public override string Run(string input)
    {
        var inputSplit = input.Split("\r\n");
        var seed = inputSplit[0].Split(' ')[1];
        var start = int.Parse(inputSplit[1].Split(' ')[2]);
        var lenght = int.Parse(inputSplit[2].Split(' ')[2]);

        var index = 0;
        while (seed.Length < start + lenght + 1)
        {
            var newPart = seed.Substring(index, index + 1);
            newPart = new string(newPart.Reverse().ToArray());
            seed += newPart;
            index++;
        }
        
        return seed.Substring(start - 1, lenght);
    }
}