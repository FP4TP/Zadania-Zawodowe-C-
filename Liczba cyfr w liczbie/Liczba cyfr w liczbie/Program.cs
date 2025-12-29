using System;

class Program
{
    static int LiczbaCyfr(int n)
    {
        int k = 0;
        do
        {
            k++;
            n /= 10;
        } while (n != 0);
        return k;
    }

    static void Main()
    {
        Console.Write("Podaj liczbę: ");
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine(LiczbaCyfr(n));
    }
}
