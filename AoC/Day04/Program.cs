// Input parsing

string[] input = File.ReadAllLines("input.txt");



// Part 1
int result1 = 0;
foreach (var line in input)
    result1 += solve(line);
Console.WriteLine(result1);

int solve(string line)
{
    int len = 1;
    while(true)
    {
        if(len == line.Length)
            break;
        if(line.Length % len > 0)
            line += new string('?', len - (line.Length % len));
        List<string> parts = new List<string>();
        for (int i = 0; i < line.Length; i += len)
            parts.Add(line.Substring(i, len));


        bool isValid = true;
        for (int k = 0; k < len; k++)
        { 
            HashSet<char> letters = new HashSet<char>();
            foreach (var part in parts)
                if (char.IsLetter(part[k]))
                    letters.Add(part[k]);
            if(letters.Count > 1)
            {
                isValid = false;
                break;
            }
        }
        if (isValid)
            return len;
        else
            len++;
    }
    return len;
}

// Part 2
int result2 = solve(string.Join("", input));
Console.WriteLine(result2);