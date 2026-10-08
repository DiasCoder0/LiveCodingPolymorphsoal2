using System;

class Kasir
{
    public void HitungTotal(double Harga, int Jumlah)
    {
        Console.WriteLine($"Total Harga: {Harga * Jumlah}");
    }
    public void HitungTotal(double Harga, int Jumlah, double Diskon)
    {
        Console.WriteLine($"Total Harga: {(Harga * Jumlah) - ((Diskon / 100) * Harga * Jumlah)}");
    }
    public void HitungTotal(double Harga, int Jumlah, bool isMember)
    {
        if (isMember)
        {
            Console.WriteLine($"Anda member, Harga cashback 5%: {Harga * Jumlah * 0.95}");
        }
        else
        {
            Console.WriteLine($"Bukan member, Harga normal: {Harga * Jumlah}");
        }
    }
}

public class Program
{
    public  static void Main()
    {
        Kasir Dias = new Kasir();
        Kasir Faiz = new Kasir();
        Kasir Parvez = new Kasir();
         Dias.HitungTotal(10000, 2);
         Faiz.HitungTotal(10000, 2, 10);
         Parvez.HitungTotal(10000, 2, true);
    } 
}