using System;

class Program
{
    static double Perimetr(double a, double b, double h)
    {
        double c = Math.Sqrt(h * h + Math.Pow((a - b) / 2, 2));

        double P = a + b + 2 * c;

        return P;
    }

    static void Main()
    {
        Console.WriteLine("Трапеция 1:");
        Console.Write("Основание a1 = ");
        double a1 = double.Parse(Console.ReadLine());
        Console.Write("Основание b1 = ");
        double b1 = double.Parse(Console.ReadLine());
        Console.Write("Высота h1 = ");
        double h1 = double.Parse(Console.ReadLine());

        Console.WriteLine("\nТрапеция 2:");
        Console.Write("Основание a2 = ");
        double a2 = double.Parse(Console.ReadLine());
        Console.Write("Основание b2 = ");
        double b2 = double.Parse(Console.ReadLine());
        Console.Write("Высота h2 = ");
        double h2 = double.Parse(Console.ReadLine());

        double P1 = Perimetr(a1, b1, h1);
        double P2 = Perimetr(a2, b2, h2);

        double S = P1 + P2;

        Console.WriteLine($"\nПериметр трапеции 1: {P1:F2}");
        Console.WriteLine($"Периметр трапеции 2: {P2:F2}");
        Console.WriteLine($"Сумма периметров: {S:F2}");
    }
}