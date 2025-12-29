using System;

class Program
{
    static void Main()
    {
        Console.Write("Podaj liczbę 1–3999: ");
        int n = int.Parse(Console.ReadLine());

        int[] val = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
        string[] rom = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };

        string wynik = "";

        for (int i = 0; i < val.Length; i++)
            while (n >= val[i])
            {
                wynik += rom[i];
                n -= val[i];
            }

        Console.WriteLine(wynik);
    }
}
