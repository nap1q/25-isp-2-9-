//Вариант 11 средний уровень
using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите стоимость покупки: ");
        double cost = double.Parse(Console.ReadLine());
        double endcost = cost;

        if (cost > 400 && cost < 600)
        {
            endcost = cost * 0.95;
            Console.WriteLine($"Скидка 5%. Итоговая стоимость: {endcost} грн");
        }
        else if (cost > 600 && cost < 1000)
        {
            endcost = cost * 0.90;
            Console.WriteLine($"Скидка 10%. Итоговая стоимость: {endcost} грн");
        }
        else
        {
            Console.WriteLine($"Без скидки. Стоимость: {endcost} грн");
        }
    }
}