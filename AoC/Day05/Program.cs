string input = File.ReadAllText("input.txt");
string[] parts = input.Split(new[] { " " }, StringSplitOptions.RemoveEmptyEntries);


var filteredParts = parts.Select(part => part[1..^1]).ToList();



HashSet<long> result = new HashSet<long>();

List<Button> buttons = new List<Button>();
foreach (var part in filteredParts)
{
    if (part == "oct")
    {
        buttons.Add(new Oct(part));
    }
    else if(part == "bksp")
    {
        buttons.Add(new Bksp(part));
    }
    else if (part[0] == '*')
    {
        buttons.Add(new Multiply(part));
    }
    else if (part[0] == '/')
    {
        buttons.Add(new Divide(part));
    }
    else if(part.Contains("->"))
    {
        buttons.Add(new Arrow(part));
    }
    else
    {
        buttons.Add(new Append(part));
    }
}


// ***************** Part 1 ******************

// 1 button pushed
foreach (var button in buttons)
{
    result.Add(button.Press(0));
}

// 2 buttons pushed
foreach (var button1 in buttons)
{
    foreach (var button2 in buttons)
    {
        result.Add(button2.Press(button1.Press(0)));
    }
}

// 3 buttons pushed
foreach (var button1 in buttons)
{
    foreach (var button2 in buttons)
    {
        foreach (var button3 in buttons)
        {
            result.Add(button3.Press(button2.Press(button1.Press(0))));
        }
    }
}

Console.WriteLine(result.Sum());


// ***************** Part 2 ******************
HashSet<long> result2 = new HashSet<long>();
solve2(0);
void solve2(long value)
{
    foreach (var button in buttons)
    {
        long newValue = button.Press(value);
        if(newValue < 10000 && !result2.Contains(newValue))
        {
            result2.Add(newValue);
            solve2(newValue);
        }
    }
}



Console.WriteLine(result2.Sum());
// Helper classes
internal class Append : Button
{
    long operand;
    public Append(string part) : base(part)
    {
        operand = long.Parse(part);
    }

    public override long Press(long value)
    {
        return value * 10 + operand;
    }
}

internal class Arrow : Button
{
    char op1, op2;
    public Arrow(string part) : base(part)
    {
        op1 = part[0];
        op2 = part[^1];
    }

    /// <summary>
    /// Replace op1 digit in value with op2
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public override long Press(long value)
    {
        string valueStr = value.ToString();
        return long.Parse(valueStr.Replace(op1, op2));
    }
}

internal abstract class Button
{
    public Button(string part)
    {
        Part = part;
    }
    public abstract long Press(long value);
    public string Part { get; }
}
internal class Oct : Button
{
    public Oct(string part) : base(part)
    {
    }

    public override long Press(long value)
    {
        return long.Parse(Convert.ToString(value, 8));
    }
}

internal class Bksp: Button
{
    public Bksp(string part) : base(part)
    {
    }
    public override long Press(long value)
    {
        return value / 10;
    }
}
internal class Multiply: Button
{
    long operand;
    public Multiply(string part) : base(part)
    {
        operand = long.Parse(part[1..]);
    }
    public override long Press(long value)
    {
        return value * operand;
    }
}


internal class Divide : Button
{
    long operand;
    public Divide(string part) : base(part)
    {
        operand = long.Parse(part[1..]);
    }
    public override long Press(long value)
    {
        return value / operand;
    }
}