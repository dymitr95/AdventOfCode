using System.Text.RegularExpressions;
using _2026.Structure;

namespace _2026.Days.Day07;

public partial class Day7Part2 : Part
{
    public override string Run(string input)
    {
        var indexByLocationName = new Dictionary<string, int>();
        const string targetName = "X";
        var equations = new List<Equation>();

        var fixedPositionPattern = MyRegex1();
        var offsetPattern = MyRegex2();
        var midpointPattern = MyRegex3();

        foreach (var rawLine in input.Split("\r\n"))
        {
            var line = MyRegex().Replace(rawLine, "").Trim();
            if (line.Length == 0) continue;

            Match match;
            if ((match = fixedPositionPattern.Match(line)).Success)
            {
                var equation = new Equation
                {
                    RightSideX = int.Parse(match.Groups[2].Value),
                    RightSideY = int.Parse(match.Groups[3].Value)
                };
                equation.AddCoefficient(GetLocationIndex(match.Groups[1].Value, indexByLocationName), 1);
                equations.Add(equation);
            }
            else if ((match = offsetPattern.Match(line)).Success)
            {
                var equation = new Equation
                {
                    RightSideX = int.Parse(match.Groups[2].Value),
                    RightSideY = int.Parse(match.Groups[3].Value)
                };
                equation.AddCoefficient(GetLocationIndex(match.Groups[1].Value, indexByLocationName), 1);
                equation.AddCoefficient(GetLocationIndex(match.Groups[4].Value, indexByLocationName), -1);
                equations.Add(equation);
            }
            else if ((match = midpointPattern.Match(line)).Success)
            {
                var equation = new Equation();
                equation.AddCoefficient(GetLocationIndex(match.Groups[1].Value, indexByLocationName), 2);
                equation.AddCoefficient(GetLocationIndex(match.Groups[2].Value, indexByLocationName), -1);
                equation.AddCoefficient(GetLocationIndex(match.Groups[3].Value, indexByLocationName), -1);
                equations.Add(equation);
            }
        }
        
        var equationCount = equations.Count;
        var locationCount = indexByLocationName.Count;
        var rightSideYColumn = locationCount + 1;
        var columnCount = locationCount + 2;

        var matrix = new Fraction[equationCount][];
        for (var rowIndex = 0; rowIndex < equationCount; rowIndex++)
        {
            matrix[rowIndex] = new Fraction[columnCount];
            Array.Fill(matrix[rowIndex], Fraction.Zero);
            foreach (var entry in equations[rowIndex].CoefficientByLocation)
                matrix[rowIndex][entry.Key] = entry.Value;
            matrix[rowIndex][locationCount] = equations[rowIndex].RightSideX;
            matrix[rowIndex][rightSideYColumn] = equations[rowIndex].RightSideY;
        }
        
        var pivotRowForLocation = new int[locationCount];
        Array.Fill(pivotRowForLocation, -1);
        var solvedRowCount = 0;

        for (var locationColumn = 0; locationColumn < locationCount && solvedRowCount < equationCount; locationColumn++)
        {
            var pivotRowIndex = -1;
            for (var rowIndex = solvedRowCount; rowIndex < equationCount; rowIndex++)
            {
                if (matrix[rowIndex][locationColumn].IsZero) continue;
                pivotRowIndex = rowIndex;
                break;
            }

            if (pivotRowIndex == -1)
                continue;

            (matrix[solvedRowCount], matrix[pivotRowIndex]) = (matrix[pivotRowIndex], matrix[solvedRowCount]);
            var pivotRow = matrix[solvedRowCount];
            
            var pivotValue = pivotRow[locationColumn];
            var nonZeroColumnsInPivotRow = new List<int>();
            for (var columnIndex = locationColumn; columnIndex < columnCount; columnIndex++)
            {
                if (pivotRow[columnIndex].IsZero) continue;
                pivotRow[columnIndex] /= pivotValue;
                nonZeroColumnsInPivotRow.Add(columnIndex);
            }
            
            for (var rowIndex = 0; rowIndex < equationCount; rowIndex++)
            {
                if (rowIndex == solvedRowCount) continue;
                var factor = matrix[rowIndex][locationColumn];
                if (factor.IsZero) continue;
                foreach (var columnIndex in nonZeroColumnsInPivotRow)
                    matrix[rowIndex][columnIndex] -= factor * pivotRow[columnIndex];
            }

            pivotRowForLocation[locationColumn] = solvedRowCount;
            solvedRowCount++;
        }
        
        if (!indexByLocationName.TryGetValue(targetName, out var targetIndex))
        {
            return "";
        }
        
        var targetRow = pivotRowForLocation[targetIndex];
        var isDetermined = targetRow >= 0;
        if (isDetermined)
        {
            for (var locationColumn = 0; locationColumn < locationCount; locationColumn++)
            {
                var isFreeLocation = pivotRowForLocation[locationColumn] == -1;
                if (isFreeLocation && !matrix[targetRow][locationColumn].IsZero)
                {
                    break;
                }
            }
        }

        var targetX = matrix[targetRow][locationCount];
        var targetY = matrix[targetRow][rightSideYColumn];
        
        return $"{targetX},{targetY}";
    }
    
    private static int GetLocationIndex(string locationName, Dictionary<string, int> indexByLocationName)
    {
        if (indexByLocationName.TryGetValue(locationName, out var index)) return index;
        
        index = indexByLocationName.Count;
        indexByLocationName[locationName] = index;
        return index;
    }

    [GeneratedRegex(@"^\s*\d+\t")]
    private static partial Regex MyRegex();
    [GeneratedRegex(@"^(\w+) is at ([+-]?\d+),\s*([+-]?\d+)$")]
    private static partial Regex MyRegex1();
    [GeneratedRegex(@"^(\w+) is ([+-]?\d+),\s*([+-]?\d+) from (\w+)$")]
    private static partial Regex MyRegex2();
    [GeneratedRegex(@"^(\w+) is between (\w+) and (\w+)$")]
    private static partial Regex MyRegex3();
}

internal class Equation
{
    public readonly Dictionary<int, Fraction> CoefficientByLocation = new();
    public Fraction RightSideX = Fraction.Zero;
    public Fraction RightSideY = Fraction.Zero;

    public void AddCoefficient(int locationIndex, int value)
    {
        CoefficientByLocation.TryGetValue(locationIndex, out var existing);
        CoefficientByLocation[locationIndex] = existing + value;
    }
}

internal readonly struct Fraction
{
    private int Numerator { get; }

    private int Denominator => field == 0 ? 1 : field;
    public bool IsZero => Numerator == 0;
    private bool IsWholeNumber => Denominator == 1;

    public static readonly Fraction Zero = new(0, 1);

    private Fraction(int numeratorValue, int denominatorValue)
    {
        switch (denominatorValue)
        {
            case 0:
                throw new DivideByZeroException();
            case < 0:
                numeratorValue = checked(-numeratorValue);
                denominatorValue = checked(-denominatorValue);
                break;
        }

        var greatestCommonDivisor = GreatestCommonDivisor(numeratorValue, denominatorValue);
        Numerator = numeratorValue / greatestCommonDivisor;
        Denominator = denominatorValue / greatestCommonDivisor;
    }

    private static int GreatestCommonDivisor(int first, int second)
    {
        first = Math.Abs(first);
        second = Math.Abs(second);
        while (second != 0)
        {
            var remainder = first % second;
            first = second;
            second = remainder;
        }

        return first == 0 ? 1 : first;
    }

    public static implicit operator Fraction(int wholeNumber) => new (wholeNumber, 1);

    public static Fraction operator +(Fraction left, Fraction right) => checked(
        new(left.Numerator * right.Denominator + right.Numerator * left.Denominator,
            left.Denominator * right.Denominator));

    public static Fraction operator -(Fraction left, Fraction right) => checked(
        new (left.Numerator * right.Denominator - right.Numerator * left.Denominator,
            left.Denominator * right.Denominator));

    public static Fraction operator *(Fraction left, Fraction right) => checked(
        new (left.Numerator * right.Numerator, left.Denominator * right.Denominator));

    public static Fraction operator /(Fraction left, Fraction right) => checked(
        new (left.Numerator * right.Denominator, left.Denominator * right.Numerator));

    public override string ToString() =>
        IsWholeNumber ? Numerator.ToString() : $"{Numerator}/{Denominator}";
}