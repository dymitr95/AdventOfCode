using _2026.Structure;
namespace _2026.Days.Day07;

public class Day7Part1 : Part
{
    public override string Run(string input)
    {
        var instructions = input.Split("\r\n").ToList();

        var coords = GetCoordinatesForLocation("SHOVEL", instructions, []);

        return $"{coords.Item1},{coords.Item2}";
    }

    private static (int, int) GetCoordinatesForLocation(string location, List<string> instructions, Dictionary<string, (int,int)> knownCoords)
    {
        var instruction = instructions.First(i => i.Split(' ')[0] == location);
        var instructionSplit = instruction.Split(' ');

        if (knownCoords.ContainsKey(instructionSplit[0]))
        {
            return knownCoords[instructionSplit[0]];
        }
        
        if (instruction.Contains("at"))
        {
            var coordsStr = instructionSplit[^1].Split(',');
            var coords = (int.Parse(coordsStr[0]), int.Parse(coordsStr[1]));
            knownCoords.Add(instructionSplit[0], coords);
            return coords;
        }

        if (instruction.Contains("from"))
        {
            var coordsStr = instructionSplit[2].Split(',');
            var dx = int.Parse(coordsStr[0]);
            var dy = int.Parse(coordsStr[1]);
            var targetCoords = GetCoordinatesForLocation(instructionSplit[^1], instructions, knownCoords);
            var coords = (targetCoords.Item1 + dx, targetCoords.Item2 + dy);
            knownCoords.Add(instructionSplit[0], coords);
            return coords;
        }

        var firstTarget = instructionSplit[^3];
        var secondTarget = instructionSplit[^1];

        var firstCoords = GetCoordinatesForLocation(firstTarget, instructions, knownCoords);
        var secondCoords = GetCoordinatesForLocation(secondTarget, instructions, knownCoords);

        var offsetX = (firstCoords.Item1 - secondCoords.Item1) / 2;
        var offsetY = (firstCoords.Item2 - secondCoords.Item2) / 2;

        var targetC = (firstCoords.Item1 - offsetX, firstCoords.Item2 - offsetY);
        
        knownCoords.Add(instructionSplit[0], targetC);
        return targetC;
    }
}