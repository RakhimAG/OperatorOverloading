namespace OperatorOverloading;

internal class Program
{
    static void Main(string[] args)
    {
        Money m1 = new Money(10, 25);
        Money m2 = new Money(5, 50);

        Console.WriteLine($"mn1 = {m1}");
        Console.WriteLine($"mn2 = {m2}");
        Console.WriteLine(new string('-', 30));

        Money sum = m1 + m2;
        Console.WriteLine($"sum = mn1 + mn2 = {sum}");

        Money diff = m1 - m2;
        Console.WriteLine($"diff = mn1 - mn2 = {diff}");
        Console.WriteLine(new string('-', 30));


        Console.WriteLine($"mn1 > mn2 : {m1 > m2}");
        Console.WriteLine($"mn1 < mn2 : {m1 < m2}");
        Console.WriteLine($"mn1 == mn2 : {m1 == m2}");
        Console.WriteLine($"mn1 != mn2 : {m1 != m2}");
        Console.WriteLine(new string('-', 30));


        Console.WriteLine("mn1++ : ");
        m1++;
        Console.WriteLine(m1);

        Console.WriteLine("\nmn1-- : ");
        m1--;
        Console.WriteLine(m1);

        if (m1 > 8)
        {
            Console.WriteLine($"\nmn1 has more than 8 dollars!");
        }
    }
}
