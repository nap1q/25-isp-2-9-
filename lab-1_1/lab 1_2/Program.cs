using System;

namespace Variant10
{
    class Program
    {
        static void Main(string[] args)
        {
            const double b = 1.3;
            Console.Write("Введите значение x: ");
            double x = double.Parse(Console.ReadLine());
            double a = Math.Pow(b, 3) + Math.Log(Math.Abs(b));
            double c = Math.Pow(a, 2) + Math.Sqrt(b);
            double y = Math.Exp(x) + Math.Pow(5.8, c);
            Console.WriteLine();
            Console.WriteLine("Результат: ");
            Console.WriteLine($"x  = {x}");
            Console.WriteLine($"b  = {b}");
            Console.WriteLine($"a  = {a:F6}");
            Console.WriteLine($"c  = {c:F6}");
            Console.WriteLine($"y  = {y:F6}");
            Console.ReadKey();
        }
    }
}