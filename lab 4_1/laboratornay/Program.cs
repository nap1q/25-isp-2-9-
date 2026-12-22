try
{
    Random random = new Random();
    int rows = 3;
    int cols = 7;
    int[,] matrix = new int[rows, cols];

    Console.WriteLine("Матрица:");
    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < cols; j++)
        {
            matrix[i, j] = random.Next(-50, 51);
            Console.Write($"{matrix[i, j],4}");
        }
        Console.WriteLine();
    }
    Console.WriteLine();

    int[] count = new int[cols];

    for (int j = 0; j < cols; j++)
    {
        for (int i = 0; i < rows; i++)
        {
            count[j]++;
        }
    }

    Console.WriteLine("Количество элементов в каждом столбце:");
    for (int j = 0; j < cols; j++)
    {
        Console.WriteLine($"Столбец {j + 1}: {count[j]} элементов");
    }
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}
