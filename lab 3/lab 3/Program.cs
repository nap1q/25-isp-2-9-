using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите N: ");
        int N = int.Parse(Console.ReadLine());

        int S = 0;
        int i = 1;

        while (i <= N)
        {
            S = S + i * i;
            i = i + 1;
        }

        Console.WriteLine($"Сумма квадратов чисел от 1 до {N} = {S}");
    }
}