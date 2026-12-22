System.String[] authors = { "Толстой", "Достоевский", "Чехов", "Пушкин", "Гоголь" };
int[] pages = { 1200, 800, 300, 250, 450 };
int[] editions = { 50000, 30000, 100000, 200000, 75000 };
int[] years = { 1869, 1880, 1904, 1833, 1842 };

for (int i = 0; i < authors.Length; i++)
{
    if (pages[i] > 150)
    {
        System.Console.WriteLine("Автор: " + authors[i]);
        System.Console.WriteLine("Количество страниц: " + pages[i]);
        System.Console.WriteLine("Тираж: " + editions[i]);
        System.Console.WriteLine("Год издания: " + years[i]);
        System.Console.WriteLine();
    }
}
