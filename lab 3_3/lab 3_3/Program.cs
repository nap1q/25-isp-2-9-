        double x = 0.2;

        while (x <= 2.2)
        {
            double y = 1.8 * x * x - Math.Sin(10 * x);
            Console.WriteLine("x = " + x + "   y = " + y);
            x = x + 0.2;
        }
