using System;
using MatrixLib;

class Program
{
    static void Main()
    {
        Console.Write("Введите количество строк n: ");
        int n = int.Parse(Console.ReadLine());

        Console.Write("Введите количество столбцов m: ");
        int m = int.Parse(Console.ReadLine());

        Random rand = new Random();

        int[,] matrix = new int[n, m];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                matrix[i, j] = rand.Next(-20, 21);
            }
        }

        Console.WriteLine("\nСгенерированная матрица:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                Console.Write(matrix[i, j] + "\t");
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nСуммы по столбцам:");
        for (int j = 0; j < m; j++)
        {
            int s = 0;
            for (int i = 0; i < n; i++) s += matrix[i, j];
            Console.Write($"  столбец[{j}] = {s}\n");
        }

        int[] vector = MatrixOperations.GetColumnWithMinSum(matrix);

        Console.WriteLine("\nВектор (столбец с минимальной суммой):");
        for (int i = 0; i < vector.Length; i++)
        {
            Console.WriteLine($"  {vector[i]}");
        }
    }
}