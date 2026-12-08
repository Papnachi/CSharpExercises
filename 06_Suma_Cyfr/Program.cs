using System;

namespace SumaCyfr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Podaj liczbe calkowita: ");
            if (!long.TryParse(Console.ReadLine(), out long liczba))
            {
                Console.WriteLine("Nieprawidlowa liczba.");
                return;
            }

            ulong wartosc = liczba < 0
                ? (ulong)(-(liczba + 1)) + 1
                : (ulong)liczba;
            int suma = 0;

            while (wartosc > 0)
            {
                suma += (int)(wartosc % 10);
                wartosc /= 10;
            }

            Console.WriteLine("Suma cyfr wynosi: " + suma);
        }
    }
}