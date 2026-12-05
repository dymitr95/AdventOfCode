using _2026.Structure;

namespace _2026.Days.Day04;

public class Day4Part2 : Part
{
    public override string Run(string input)
    {
        var barcodes = input.Split("\r\n");
        var barcode = string.Join("", barcodes);

        return GetShortestSequence(barcode).ToString();
    }

    private static int GetShortestSequence(string barcode)
    {
        var length = 0;
        
        while (true)
        {
            length++;
            var positions = new Dictionary<int, char>();
            var solved = true;
            for (var i = 0; i < barcode.Length; i++)
            {
                if (barcode[i] == '?')
                {
                    continue;
                }

                var position = i % length;
                if (positions.TryGetValue(position, out var value) && value != barcode[i])
                {
                    solved = false;
                    break;
                }

                if (!positions.ContainsKey(position))
                {
                    positions.Add(position, barcode[i]);
                }
                
            }

            if (solved)
            {
                break;
            }
        }

        return length;
    }
    
}