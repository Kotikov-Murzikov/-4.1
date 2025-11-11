
Console.Write("Введите первое число: ");
double y = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите второе число: ");
double x = Convert.ToDouble(Console.ReadLine());

if (y > x)
{
    Console.WriteLine($"{y} больше чем {x}");
}
else if (x > y)
{
    Console.WriteLine($"{x} больше чем {y}");
}
else if (x == y)
{
    Console.WriteLine($"Числа равны");
}