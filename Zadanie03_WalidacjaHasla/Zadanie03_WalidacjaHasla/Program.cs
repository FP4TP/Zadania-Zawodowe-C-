using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.Write("Podaj hasło: ");
        string pwd = Console.ReadLine();

        bool ok = pwd.Length >= 8 &&
                  pwd.Any(char.IsDigit) &&
                  pwd.Any(char.IsUpper);

        Console.WriteLine(ok ? "Hasło poprawne" : "Hasło nie spełnia wymagań");
    }
}
