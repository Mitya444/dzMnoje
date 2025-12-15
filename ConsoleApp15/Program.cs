int[,] arrange = new int[9, 9];

for (int i = 0; i < 9; i++)
{
    for (int j = 0; j < 9; j++)
    {
        arrange[i, j] = (i+1) * (j+1);
    }
}

for (int i = 0; i < 9; i++)
{
    for (int j = 0; j < 9; j++)
    {
        Console.Write(arrange[i, j] + " ");
    }
    Console.WriteLine();
}