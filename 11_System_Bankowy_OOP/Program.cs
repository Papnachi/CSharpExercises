using System;
using System.Collections.Generic;

namespace SystemBankowy
{
    internal class Konto
    {
        public string Wlasciciel { get; private set; }
        public decimal Saldo { get; private set; }

        public Konto(string wlasciciel, decimal saldoPoczatkowe)
        {
            Wlasciciel = wlasciciel;
            Saldo = saldoPoczatkowe;
        }

        public void Wplac(decimal kwota)
        {
            if (kwota <= 0)
            {
                Console.WriteLine("Kwota musi byc wieksza od zera.");
                return;
            }

            Saldo += kwota;
            Console.WriteLine("Wplata zostala wykonana.");
        }

        public void Wyplac(decimal kwota)
        {
            if (kwota <= 0)
                Console.WriteLine("Kwota musi byc wieksza od zera.");
            else if (kwota > Saldo)
                Console.WriteLine("Brak wystarczajacych srodkow.");
            else
            {
                Saldo -= kwota;
                Console.WriteLine("Wyplata zostala wykonana.");
            }
        }

        public void PokazSaldo()
        {
            Console.WriteLine("Wlasciciel: " + Wlasciciel);
            Console.WriteLine("Saldo: " + Saldo.ToString("F2") + " PLN");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Konto> konta = new List<Konto>
            {
                new Konto("Jan Kowalski", 500m),
                new Konto("Anna Nowak", 1200m)
            };

            Console.Write("Wybierz konto (1-{0}): ", konta.Count);
            if (!int.TryParse(Console.ReadLine(), out int numer) || numer < 1 || numer > konta.Count)
            {
                Console.WriteLine("Nieprawidlowy numer konta.");
                return;
            }

            Konto konto = konta[numer - 1];
            bool dziala = true;

            while (dziala)
            {
                Console.WriteLine("\nKONTO: " + konto.Wlasciciel);
                Console.WriteLine("1 - Pokaz saldo");
                Console.WriteLine("2 - Wplac");
                Console.WriteLine("3 - Wyplac");
                Console.WriteLine("0 - Zakoncz");
                Console.Write("Wybor: ");

                string wybor = Console.ReadLine() ?? "";

                switch (wybor)
                {
                    case "1":
                        konto.PokazSaldo();
                        break;
                    case "2":
                        Console.Write("Kwota wplaty: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal wplata))
                            konto.Wplac(wplata);
                        else
                            Console.WriteLine("Niepoprawna kwota.");
                        break;
                    case "3":
                        Console.Write("Kwota wyplaty: ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal wyplata))
                            konto.Wyplac(wyplata);
                        else
                            Console.WriteLine("Niepoprawna kwota.");
                        break;
                    case "0":
                        dziala = false;
                        break;
                    default:
                        Console.WriteLine("Nieznana opcja.");
                        break;
                }
            }
        }
    }
}