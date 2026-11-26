// Star patterns built with for loops.
int n = 5;

Console.WriteLine("--- Triangle ---");               Triangle(n);           Console.WriteLine();
Console.WriteLine("--- Pyramid ---");                Pyramid(n);            Console.WriteLine();
Console.WriteLine("--- Pyramid (nested loops) ---"); PyramidNestedLoops(n); Console.WriteLine();
Console.WriteLine("--- Upside-down ---");            UpsideDown(n);         Console.WriteLine();
Console.WriteLine("--- Christmas tree ---");         ChristmasTree(n);      Console.WriteLine();
Console.WriteLine("--- Diamond ---");                Diamond(n);

void Triangle(int n)
{
    for (int i = 1; i <= n; i++)
        Console.WriteLine(new string('*', i));
}

void Pyramid(int n)
{
    for (int i = 0; i < n; i++)
        Console.WriteLine(new string(' ', n - i - 1) + new string('*', 2 * i + 1));
}

void UpsideDown(int n)
{
    for (int i = n - 1; i >= 0; i--)
        Console.WriteLine(new string(' ', n - i - 1) + new string('*', 2 * i + 1));
}

void ChristmasTree(int n)
{
    Pyramid(n);
    for (int t = 0; t < 2; t++)
        Console.WriteLine(new string(' ', n - 2) + "|||");
}

void Diamond(int n)
{
    Pyramid(n);
    for (int i = n - 2; i >= 0; i--)
        Console.WriteLine(new string(' ', n - i - 1) + new string('*', 2 * i + 1));
}

// Same as Pyramid(), but with nested loops.
void PyramidNestedLoops(int n)
{
    for (int i = 0; i < n; i++)
    {
        for (int j = 0; j < n - i - 1; j++)
            Console.Write(" ");
        for (int j = 0; j < 2 * i + 1; j++)
            Console.Write("*");
        Console.WriteLine();
    }
}
