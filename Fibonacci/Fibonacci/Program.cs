using System;

class Program
{
    static void Main()
    {
        Console.Write("Ile liczb wypisać? ");
        int n = int.Parse(Console.ReadLine());

        long a = 0, b = 1;

        for (int i = 0; i < n; i++)
        {
            Console.Write(a + " ");
            long c = a + b;
            a = b;
            b = c;
        }
    }
}
