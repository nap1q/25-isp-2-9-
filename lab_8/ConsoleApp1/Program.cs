       Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введите значение (ЧЧ:ММ:СС): ");
        string s = Console.ReadLine();
        Console.WriteLine(DateTime.TryParse(s, out _) ? "Это время." : "Это НЕ время.");

        DateTime now = DateTime.Now;
        Console.Write("Длительность мойки (мин): ");
        int min = int.Parse(Console.ReadLine());
        Console.Write("Отсрочка (часов): ");
        int hrs = int.Parse(Console.ReadLine());

        DateTime start = now.AddHours(hrs);
        DateTime end = start.AddMinutes(min);

        Console.WriteLine($"Начало мойки:  {start:dd.MM.yyyy HH:mm:ss}");
        Console.WriteLine($"Конец мойки:   {end:dd.MM.yyyy HH:mm:ss}");
    }
