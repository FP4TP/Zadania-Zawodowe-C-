using System;

class Program
{
    static void Main()
    {
        Console.Write("Podaj PESEL: ");
        string pesel = Console.ReadLine();

        if (pesel.Length != 11)
        {
            Console.WriteLine("Niepoprawna długość.");
            return;
        }

        int[] wagi = { 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };
        int suma = 0;

        for (int i = 0; i < 10; i++)
            suma += wagi[i] * (pesel[i] - '0');

        int kontrolna = (10 - (suma % 10)) % 10;

        if (kontrolna == pesel[10] - '0')
            Console.WriteLine("PESEL poprawny");
        else
            Console.WriteLine("PESEL błędny");
    }
}
