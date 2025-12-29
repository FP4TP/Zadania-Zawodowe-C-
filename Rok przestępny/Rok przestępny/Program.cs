using System;

class Program
{
    static bool CzyPrzestepny(int r)
    {
        return (r % 4 == 0 && r % 100 != 0) || r % 400 == 0;
    }

    static void Main()
    {
        Console.Write("Podaj rok: ");
        int r = int.Parse(Console.ReadLine());
        Console.WriteLine(CzyPrzestepny(r));
    }
}
