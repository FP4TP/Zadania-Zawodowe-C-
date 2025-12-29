using System;

class Program
{
    static void Main()
    {
        int[] t = { 1, 2, 3, 2, 1 };
        bool sym = true;

        for (int i = 0; i < t.Length / 2; i++)
            if (t[i] != t[t.Length - 1 - i])
                sym = false;

        Console.WriteLine(sym ? "Symetryczna" : "Niesymetryczna");
    }
}
