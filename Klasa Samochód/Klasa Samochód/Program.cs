using System;

class Samochod
{
    public string Marka;
    public string Model;
    public int Rok;

    public Samochod(string m, string md, int r)
    {
        Marka = m;
        Model = md;
        Rok = r;
    }

    public void Opis()
    {
        Console.WriteLine($"{Marka} {Model}, rok {Rok}");
    }
}

class Program
{
    static void Main()
    {
        Samochod s = new Samochod("Audi", "A4", 2015);
        s.Opis();
    }
}
