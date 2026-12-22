using MatrixLib;

Random random = new Random();
int[,] mas = new int[5, 8];

for (int i = 0; i < mas.GetLength(0); i++)
{
    for (int j = 0; j < mas.GetLength(1); j++)
    {
        mas[i, j] = random.Next(-20, 21);
        Console.Write($"{mas[i, j], 6} ");
    }
    Console.WriteLine();
}

int[] vector = OurClassLibrary.GetColumnWithMinSum(mas);
Console.WriteLine($"\nВектор: {string.Join(" ", vector)}");
