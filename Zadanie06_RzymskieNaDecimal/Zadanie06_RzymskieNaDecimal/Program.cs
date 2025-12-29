using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Podaj liczbę rzymską: ");
        string r = Console.ReadLine().ToUpper();

        Dictionary<char, int> map = new()
        {
            {'I',1},{'V',5},{'X',10},{'L',50},
            {'C',100},{'D',500},{'M',1000}
        };

        int suma = 0;

        for (int i = 0; i < r.Length; i++)
        {
            int v = map[r[i]];
            if (i + 1 < r.Length && map[r[i + 1]] > v)
                suma -= v;
            else
                suma += v;
        }

        Console.WriteLine(suma);
    }
}
