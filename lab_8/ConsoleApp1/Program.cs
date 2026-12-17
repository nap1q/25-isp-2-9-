using System;
using System.Globalization;

namespace DishwasherScheduler
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Проверка типа данных");
            Console.WriteLine("Введите значение для проверки (формат ЧЧ:ММ:СС):");
            string input = Console.ReadLine();

            if (IsTimeValue(input))
            {
                Console.WriteLine($" Значение \"{input}\" является корректным временем.");
            }
            else
            {
                Console.WriteLine($" Значение \"{input}\" НЕ является корректным временем.");
            }

            Console.WriteLine();
            Console.WriteLine("Посудомоечная машина ");
            DateTime currentTime = DateTime.Now;
            Console.WriteLine($"Текущая дата и время: {currentTime.ToString("dd.MM.yyyy HH:mm:ss")}");
            int durationMinutes = GetPositiveInteger("Введите длительность работы посудомоечной машины (в минутах): ");
            int delayHours = GetPositiveInteger("Введите время отсрочки начала запуска (в часах): ");
            DateTime startTime = currentTime.AddHours(delayHours);
            DateTime endTime = startTime.AddMinutes(durationMinutes);
            Console.WriteLine();
            Console.WriteLine("РЕЗУЛЬТАТЫ");
            Console.WriteLine($"Момент нажатия кнопки «Пуск»:    {currentTime.ToString("dd.MM.yyyy HH:mm:ss")}");
            Console.WriteLine($"Отсрочка запуска:                {delayHours} ч.");
            Console.WriteLine($"Длительность мойки:              {durationMinutes} мин.");
            Console.WriteLine($"Дата и время НАЧАЛА мойки:       {startTime.ToString("dd.MM.yyyy HH:mm:ss")}");
            Console.WriteLine($"Дата и время ОКОНЧАНИЯ мойки:    {endTime.ToString("dd.MM.yyyy HH:mm:ss")}");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
        static bool IsTimeValue(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            if (TimeSpan.TryParseExact(input, "hh\\:mm\\:ss", CultureInfo.InvariantCulture, out TimeSpan timeSpan))
            {
                string[] parts = input.Split(':');
                if (parts.Length == 3)
                {
                    int hours = int.Parse(parts[0]);
                    int minutes = int.Parse(parts[1]);
                    int seconds = int.Parse(parts[2]);

                    if (hours >= 0 && hours <= 23 &&
                        minutes >= 0 && minutes <= 59 &&
                        seconds >= 0 && seconds <= 59)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
        static int GetPositiveInteger(string prompt)
        {
            int value;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out value) && value >= 0)
                {
                    return value;
                }
                else
                {
                    Console.WriteLine("Ошибка! Введите неотрицательное целое число.");
                }
            }
        }
    }
}