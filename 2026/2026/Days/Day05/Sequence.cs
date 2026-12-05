namespace _2026.Days.Day05;

public class Sequence
{
    public int Value { get; set; } = 0;

    public void Append(int value)
    {
        if(Value.ToString().Length == 4) return;
        Value = Value == 0 ? Value = value : Value = int.Parse(Value.ToString() + value);
    }

    public void Multiply(int value)
    {
        if(Value * value > 9999) return;
        Value *= value;
    }
    
    public void Divide(int value)
    {
        Value /= value;
    }
    
    public void Replace(int oldValue, int newValue)
    {
        var valueStr = Value.ToString();
        Value = int.Parse(valueStr.Replace(oldValue.ToString(), newValue.ToString()));
    }
        
    public void ToOctal()
    {
        if(int.Parse(Convert.ToString(Value, 8)) > 9999) return;
        Value = int.Parse(Convert.ToString(Value, 8));
    }
    
    public void Backspace()
    {
        var valueStr = Value.ToString();
        valueStr = string.Join("", valueStr.Take(valueStr.Length - 1));
        if (string.IsNullOrEmpty(valueStr))
        {
            Value = 0;
            return;
        }

        Value = int.Parse(valueStr);
    }

}