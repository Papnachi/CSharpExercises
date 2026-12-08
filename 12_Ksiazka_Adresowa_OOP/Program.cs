using System;
using System.Collections.Generic;

namespace KsiazkaAdresowa
{
    internal class Kontakt
    {
        public string Imie { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }

        public Kontakt(string imie, string telefon, string email)
        {
            Imie = imie;
            Telefon = telefon;
            Email = email;
        }

        public void Wyswietl()
        {
            Console.WriteLine("Imie i nazwisko: " + Imie);
            Console.WriteLine("Telefon: " + Telefon);
            Console.WriteLine("E-mail: " + Email);
            Console.WriteLine("--------------------");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Kontakt> kontakty = new List<Kontakt>();
            bool dziala = true;

            while (dziala)
            {
                Console.WriteLine("\nKSIAZKA ADRESOWA");
                Console.WriteLine("1 - Dodaj kontakt");
                Console.WriteLine("2 - Wyswietl kontakty");
                Console.WriteLine("3 - Wyszukaj kontakt");
                Console.WriteLine("4 - Usun kontakt");
                Console.WriteLine("0 - Zakoncz");
                Console.Write("Wybor: ");

                string wybor = Console.ReadLine() ?? "";

                switch (wybor)
                {
                    case "1":
                        DodajKontakt(kontakty);
                        break;
                    case "2":
                        WyswietlKontakty(kontakty);
                        break;
                    case "3":
                        WyszukajKontakt(kontakty);
                        break;
                    case "4":
                        UsunKontakt(kontakty);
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

        private static void DodajKontakt(List<Kontakt> kontakty)
        {
            Console.Write("Imie i nazwisko: ");
            string imie = Console.ReadLine() ?? "";
            Console.Write("Telefon: ");
            string telefon = Console.ReadLine() ?? "";
            Console.Write("E-mail: ");
            string email = Console.ReadLine() ?? "";

            kontakty.Add(new Kontakt(imie, telefon, email));
            Console.WriteLine("Kontakt dodany.");
        }

        private static void WyswietlKontakty(List<Kontakt> kontakty)
        {
            if (kontakty.Count == 0)
            {
                Console.WriteLine("Ksiazka adresowa jest pusta.");
                return;
            }

            foreach (Kontakt kontakt in kontakty)
                kontakt.Wyswietl();
        }

        private static void WyszukajKontakt(List<Kontakt> kontakty)
        {
            Console.Write("Podaj imie lub nazwisko do wyszukania: ");
            string szukanaFraza = Console.ReadLine() ?? "";
            bool znaleziono = false;

            foreach (Kontakt kontakt in kontakty)
            {
                if (kontakt.Imie.IndexOf(szukanaFraza, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    kontakt.Wyswietl();
                    znaleziono = true;
                }
            }

            if (!znaleziono)
                Console.WriteLine("Nie znaleziono kontaktu.");
        }

        private static void UsunKontakt(List<Kontakt> kontakty)
        {
            Console.Write("Podaj dokladne imie i nazwisko kontaktu do usuniecia: ");
            string imie = Console.ReadLine() ?? "";

            Kontakt? znaleziony = kontakty.Find(k =>
                k.Imie.Equals(imie, StringComparison.OrdinalIgnoreCase));

            if (znaleziony == null)
                Console.WriteLine("Nie znaleziono kontaktu.");
            else
            {
                kontakty.Remove(znaleziony);
                Console.WriteLine("Kontakt usuniety.");
            }
        }
    }
}