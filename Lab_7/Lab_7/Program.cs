String[] authors = { "Толстой", "Достоевский", "Чехов", "Пушкин", "Гоголь" };
int[] pages = { 1200, 800, 300, 250, 450 };
int[] editions = { 50000, 30000, 100000, 200000, 75000 };
int[] years = { 1869, 1880, 1904, 1833, 1842 };

for (int i = 0; i < authors.Length; i++)
{
    if (pages[i] > 150)
    {
        Console.WriteLine("Автор: " + authors[i]);
        Console.WriteLine("Количество страниц: " + pages[i]);
        Console.WriteLine("Тираж: " + editions[i]);
        Console.WriteLine("Год издания: " + years[i]);
        Console.WriteLine();
    }
}
