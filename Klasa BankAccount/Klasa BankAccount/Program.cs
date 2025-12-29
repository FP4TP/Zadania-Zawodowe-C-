using System;

class BankAccount
{
    private decimal saldo = 0;

    public void Wplac(decimal k) => saldo += k;

    public void Wyplac(decimal k)
    {
        if (k <= saldo) saldo -= k;
        else Console.WriteLine("Brak środków");
    }

    public void Pokaz() => Console.WriteLine("Saldo: " + saldo);
}

class Program
{
    static void Main()
    {
        BankAccount b = new BankAccount();
        b.Wplac(100);
        b.Wyplac(30);
        b.Pokaz();
    }
}
