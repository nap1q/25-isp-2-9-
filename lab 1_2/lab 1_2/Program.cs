try
{
    Console.Write("Введите трёхзначное число: ");
    int n = int.Parse(Console.ReadLine());

    int first = n / 100;
    int second = (n / 10) % 10;
    int third = n % 10;

    int result = second * 100 + first * 10 + third;

    Console.WriteLine($"Результат: {result}");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}