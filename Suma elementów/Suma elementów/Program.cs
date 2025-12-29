using System;

class Program
{
    static int SumaParzystych(int[] t)
    {
        int s = 0;
        foreach (int x in t)
            if (x % 2 == 0) s += x;
        return s;
    }

    static void Main()
    {
        int[] t = { 1, 2, 3, 4, 6 };
        Console.WriteLine(SumaParzystych(t));
    }
}
