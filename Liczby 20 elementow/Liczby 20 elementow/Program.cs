using System;

class Program
{
    static void Main()
    {
        Random r = new Random();
        int[] t = new int[20];
        double suma = 0;

        for (int i = 0; i < 20; i++)
        {
            t[i] = r.Next(1, 101);
            suma += t[i];
        }

        double avg = suma / 20;
        int licz = 0;

        foreach (int x in t)
            if (x > avg) licz++;

        Console.WriteLine("Średnia = " + avg);
        Console.WriteLine("Liczb > średniej: " + licz);
    }
}
