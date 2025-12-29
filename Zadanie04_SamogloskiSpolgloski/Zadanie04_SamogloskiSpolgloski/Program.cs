using System;

class Program
{
    static void Main()
    {
        Console.Write("Podaj tekst: ");
        string t = Console.ReadLine().ToLower();

        string sam = "aeiouyąęó";
        int s = 0, sp = 0;

        foreach (char c in t)
        {
            if (char.IsLetter(c))
            {
                if (sam.Contains(c)) s++;
                else sp++;
            }
        }

        Console.WriteLine($"Samogłoski: {s}, Spółgłoski: {sp}");
    }
}
