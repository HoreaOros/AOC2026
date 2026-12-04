using System.Runtime.CompilerServices;

string[] input = File.ReadAllLines("input.txt");

char[,] forrest = new char[input.Length, input[0].Length];
for (int i = 0; i < input.Length; i++)
{
    for (int j = 0; j < input[0].Length; j++)
    {
        forrest[i, j] = input[i][j];
    }
}

int LIN = forrest.GetLength(0);
int COL = forrest.GetLength(1);

// part 1
long result1 = 0;
for (int i = 0; i < LIN; i++)
{
    for (int j = 0; j < COL; j++)
    {
        if (forrest[i, j] == '#')
        {
            for(int k = 1; k < Math.Min(LIN - i, COL - j); k++)
            {
                if (forrest[i + k, j + k] == '#' 
                    && forrest[i + k, j] == '#' 
                    && forrest[i, j + k] == '#' )
                {
                    result1++;
                }
            }
        }
    }   
}
Console.WriteLine(result1);



// part 2
long result2 = 0;
for (int i = 0; i < LIN; i++)
{
    for (int j = 0; j < COL; j++)
    {
        if (forrest[i, j] == '#')
        {
            for (int s = 1; s < LIN - i; s++)
            {
                for(int t = 1; t < COL - j; t++)
                {
                    int l2, c2, l3, c3, l4, c4;
                    l2 = i + s; c2 = j + t;
                    l3 = i + s + t; c3 = j + t - s;
                    l4 = i + t; c4 = j - s;
                    if (isInMatrix(l2, c2, LIN, COL) && isInMatrix(l3, c3, LIN, COL) && isInMatrix(l4, c4, LIN, COL))
                        if (forrest[l2, c2] == '#' && forrest[l3, c3] == '#' && forrest[l4, c4] == '#')
                            result2++;
                }
            }
        }
    }
}

bool isInMatrix(int lin, int col, int LIN, int COL)
{
    return lin >= 0 && lin < LIN && col >= 0 && col < COL;
}

Console.WriteLine(result1 + result2);