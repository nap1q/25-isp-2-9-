        Console.Write("Введите номер месяца (от 1 до 12): ");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int month))
        {
            if (month >= 1 && month <= 12)
            {
                string season;

                if (month == 12 || month == 1 || month == 2)
                {
                    season = "Зима";
                }
                else if (month >= 3 && month <= 5)
                {
                    season = "Весна";
                }
                else if (month >= 6 && month <= 8)
                {
                    season = "Лето";
                }
                else
                {
                    season = "Осень";
                }

                Console.WriteLine($"Месяц {month}  это {season.ToLower()}.");
            }
            else
            {
                Console.WriteLine("Ошибка: введено недопустимое число. Введите число от 1 до 12.");
            }
        }
        else
        {
            Console.WriteLine("Ошибка: введено не число. Введите число от 1 до 12.");
        }