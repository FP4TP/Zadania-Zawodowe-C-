using System;

class Program
{
    static void Main()
    {
        Console.Write("Podaj liczbę: ");
        int n = int.Parse(Console.ReadLine());

        string wynik = "";

        do
        {
            wynik = (n % 2) + wynik;
            n /= 2;
        } while (n > 0);

        Console.WriteLine(wynik);
    }
}
