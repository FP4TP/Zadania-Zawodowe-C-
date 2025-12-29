using System;

class Program
{
    static void Main()
    {
        Console.Write("Podaj 6-cyfrową liczbę: ");
        string s = Console.ReadLine();

        int a = (s[0] - '0') + (s[1] - '0') + (s[2] - '0');
        int b = (s[3] - '0') + (s[4] - '0') + (s[5] - '0');

        Console.WriteLine(a == b ? "Szczęśliwa" : "Normalna");
    }
}
