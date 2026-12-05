using _2026.Structure;

namespace _2026.Days.Day05;

public class Day5Part2 : Part
{
    public override string Run(string input)
    {
        var buttons = input.Replace("[", string.Empty).Replace("]", string.Empty).Split(' ');
        var values = new HashSet<int>();

        var queue = new Queue<int>();
        queue.Enqueue(0);

        while (queue.Count > 0)
        {
            var value = queue.Dequeue();
            
            foreach (var button in buttons)
            {
                var sequence = new Sequence();
                sequence.Value = value;
                
                if (button.Contains("->"))
                {
                    var buttonSplit = button.Split("->");
                    sequence.Replace(int.Parse(buttonSplit[0]), int.Parse(buttonSplit[1]));
                } else if (button.Contains('*'))
                {
                    var buttonSplit = button.Split('*');
                    sequence.Multiply(int.Parse(buttonSplit[1]));
                } else if (button.Contains('/'))
                {
                    var buttonSplit = button.Split('/');
                    sequence.Divide(int.Parse(buttonSplit[1]));
                } else if (button == "oct")
                {
                    sequence.ToOctal();
                } else if (button == "bksp")
                {
                    sequence.Backspace();
                }
                else
                {
                    sequence.Append(int.Parse(button));
                }

                if (!values.Add(sequence.Value)) continue;
                queue.Enqueue(sequence.Value);
            }
        }
        
        return values.Sum().ToString();
    }
}