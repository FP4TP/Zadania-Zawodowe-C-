using System;

class Program
{
    static void Main()
    {
        int[] t = { 1, 1, 0, 1, 1, 1, 0, 1 };
        int max = 0, curr = 0;

        foreach (int x in t)
        {
            if (x == 1) curr++;
            else curr = 0;

            if (curr > max) max = curr;
        }

        Console.WriteLine("Najdłuższy ciąg jedynek = " + max);
    }
}
