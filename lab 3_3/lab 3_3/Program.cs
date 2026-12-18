using System;

class Program
{
    static double f(double x)
    {
        return 1.8 * x * x - Math.Sin(10 * x);
    }

    static void Main()
    {
        double x = 0.2;

        while (x <= 2.2)
        {
            double y = f(x);
            Console.WriteLine("x = " + x + "   y = " + y);
            x = x + 0.2;
        }
    }
}