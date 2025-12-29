using System;

class Osoba
{
    public string Imie;
    public string Nazwisko;
    public int Wiek;

    public void PrzedstawSie()
    {
        Console.WriteLine($"Cześć, jestem {Imie} {Nazwisko}, mam {Wiek} lat.");
    }
}

class Program
{
    static void Main()
    {
        Osoba o = new Osoba { Imie = "Jan", Nazwisko = "Kowalski", Wiek = 25 };
        o.PrzedstawSie();
    }
}
