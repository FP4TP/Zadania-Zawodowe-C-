using System;

class Program
{
    static void Main()
    {
        Console.Write("Podaj tekst: ");
        string s = Console.ReadLine().ToLower();

        char[] arr = s.ToCharArray();
        Array.Reverse(arr);

        if (s == new string(arr))
            Console.WriteLine("Palindrom");
        else
            Console.WriteLine("Nie jest palindromem");
    }
}
