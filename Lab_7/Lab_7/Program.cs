Film[] films = new Film[5];

for (int i = 0; i < films.Length; i++)
{
    Console.Write("Введите название фильма: ");
    films[i].title = Console.ReadLine()!;
    Console.Write("Введите час начала сеанса (0-23): ");
    films[i].sessionHour = int.Parse(Console.ReadLine()!);
    Console.Write("Введите продолжительность сеанса (минуты): ");
    films[i].duration = int.Parse(Console.ReadLine()!);
    Console.Write("Введите жанр: ");
    films[i].genre = Console.ReadLine()!;
    Console.Write("Введите бюджет: ");
    films[i].budget = int.Parse(Console.ReadLine()!);
    Console.WriteLine();
}
for (int i = 0; i < films.Length; i++)
{
    if (films[i].sessionHour > 18 && films[i].duration > 100)
    {
        films[i].Print();
    }
}

struct Film
{
    public string title;
    public int sessionHour;
    public int duration;
    public string genre;
    public int budget;

    public void Print()
    {
        Console.WriteLine($"Название: {title}, Время сеанса: {sessionHour}:00, " +
                          $"Продолжительность: {duration} мин, Жанр: {genre}, Бюджет: {budget}");
    }
}