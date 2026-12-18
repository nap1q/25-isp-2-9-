using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите x: ");
        double x = double.Parse(Console.ReadLine());

        Console.Write("Введите количество членов ряда n: ");
        int n = int.Parse(Console.ReadLine());

        double a = x;
        double S = a;

        for (int k = 1; k < n; k++)
        {
            a = a * (-x * x) / ((2 * k) * (2 * k + 1));
            S = S + a;
        }
        Console.WriteLine($"Сумма {n} членов ряда = {S}");
    }
}