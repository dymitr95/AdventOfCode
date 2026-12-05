using _2026.Structure;

namespace _2026.Days.Day05;

public class Day5Part1 : Part
{
    public override string Run(string input)
    {
        var commands = input.Replace("[", string.Empty).Replace("]", string.Empty).Split(' ');
        var variants = GetAllVariants(commands).ToList();
        var values = new HashSet<int>();
        
        foreach (var variant in variants)
        {
            var buttons = variant.Split(' ');
            var sequence = new Sequence();
            
            foreach (var button in buttons)
            {
                if (button.Contains("->"))
                {
                    var buttonSplit = button.Split("->");
                    sequence.Replace(int.Parse(buttonSplit[0]), int.Parse(buttonSplit[1]));
                    continue;
                }

                if (button.Contains('*'))
                {
                    var buttonSplit = button.Split('*');
                    sequence.Multiply(int.Parse(buttonSplit[1]));
                    continue;
                }
                
                if (button.Contains('/'))
                {
                    var buttonSplit = button.Split('/');
                    sequence.Divide(int.Parse(buttonSplit[1]));
                    continue;
                }

                if (button == "oct")
                {
                    sequence.ToOctal();
                    continue;
                }
                
                if (button == "bksp")
                {
                    sequence.Backspace();
                    continue;
                }
                
                sequence.Append(int.Parse(button));
            }

            if (values.Contains(sequence.Value))
            {
                continue;
            }

            values.Add(sequence.Value);
        }
        
        return values.Sum().ToString();
    }

    private static IEnumerable<string> GetAllVariants(string[] commands)
    {
        return from a in commands
            from b in commands
            from c in commands
            select a + ' ' + b + ' ' + c;
    }
}