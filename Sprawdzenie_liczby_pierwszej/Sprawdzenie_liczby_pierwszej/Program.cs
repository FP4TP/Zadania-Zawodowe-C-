using System;

class Program
{
    static void Main()
    {
        Console.Write("Podaj liczbę: ");
        int n = int.Parse(Console.ReadLine());

        if (n < 2) { Console.WriteLine("Nie pierwsza"); return; }

        for (int i = 2; i * i <= n; i++)
            if (n % i == 0)
            {
                Console.WriteLine("Nie pierwsza");
                return;
            }

        Console.WriteLine("Pierwsza");
    }
}
