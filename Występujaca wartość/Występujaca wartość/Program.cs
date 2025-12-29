using System;

class Program
{
    static void Main()
    {
        int[] t = { 1, 3, 3, 2, 5, 3, 2, 1 };

        int maxCount = 0;
        int value = t[0];

        for (int i = 0; i < t.Length; i++)
        {
            int count = 0;
            for (int j = 0; j < t.Length; j++)
                if (t[j] == t[i]) count++;

            if (count > maxCount)
            {
                maxCount = count;
                value = t[i];
            }
        }

        Console.WriteLine("Najczęściej: " + value);
    }
}
