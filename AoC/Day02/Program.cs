string input = File.ReadAllText("input.txt");
Console.WriteLine(input);

// roygbv
int solve(string program)
{
    Dictionary<char, int> colorCounts = new Dictionary<char, int>
            {
                { 'r', 0 },
                { 'o', 1 },
                { 'y', 2 },
                { 'g', 3 },
                { 'b', 4 },
                { 'v', 5 }
            };

    int[,] d = new int[6, 6] {  { 6, 1, 2, 3, 4, 5 },
                                { 5, 6, 1, 2, 3, 4 },
                                { 4, 5, 6, 1, 2, 3 },
                                { 3, 4, 5, 6, 1, 2 },
                                { 2, 3, 4, 5, 6, 1 },
                                { 1, 2, 3, 4, 5, 6 },
                         };
    char currentColor = 'r';
    int distance = 0;
    foreach (char c in program)
    {
        distance += d[colorCounts[currentColor], colorCounts[c]];
        currentColor = c;
    }
    return distance;
}


Console.WriteLine(solve(input));

Dictionary<char, int> orderC = new Dictionary<char, int>
{
    { 'r', 0 },
    { 'v', 1 },
    { 'b', 2 },
    { 'g', 3 },
    { 'y', 4 },
    { 'o', 5 },
};

var sorted = input.ToList();
sorted.Sort((x, y) => orderC[x] - orderC[y]);
string s = string.Concat(sorted);

Console.WriteLine(s);
Console.WriteLine(solve(s));

