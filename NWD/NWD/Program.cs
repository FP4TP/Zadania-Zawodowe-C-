using System;

class Program
{
    static void Main()
    {
        Console.Write("Podaj a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Podaj b: ");
        int b = int.Parse(Console.ReadLine());

        while (b != 0)
        {
            int t = b;
            b = a % b;
            a = t;
        }

        Console.WriteLine("NWD = " + a);
    }
}
