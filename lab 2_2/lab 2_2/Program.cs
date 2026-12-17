using System;

class Program
{
    static void Main()
    {
        //Вариант 1
        double a = -3, b = 3.5;
        Console.WriteLine($"Вариант 1: a={a}, b={b}");
        Process(ref a, ref b);
        Console.WriteLine($"Результат: a={a}, b={b}\n");

        //Вариант 2
        a = 5.8; b = 2.7;
        Console.WriteLine($"Вариант 2: a={a}, b={b}");
        Process(ref a, ref b);
        Console.WriteLine($"Результат: a={a}, b={b}\n");

        //Вариант 3
        a = 8; b = -3.5;
        Console.WriteLine($"Вариант 3: a={a}, b={b}");
        Process(ref a, ref b);
        Console.WriteLine($"Результат: a={a}, b={b}");
    }

    static void Process(ref double a, ref double b)
    {
        if (a * b < 0)
        {   
            a = -a;
            b = -b;
        }
        else
        {
            a = 0;
            b = 0;
        }
    }
}