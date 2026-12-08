using System;

namespace LicznikZnakow
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Podaj tekst: ");
            string tekst = Console.ReadLine() ?? "";

            Console.Write("Jaki znak policzyc? ");
            string wejscie = Console.ReadLine() ?? "";

            if (wejscie.Length == 0)
            {
                Console.WriteLine("Nie podano znaku.");
                return;
            }

            char szukanyZnak = wejscie[0];
            int licznik = 0;

            foreach (char znak in tekst)
            {
                if (char.ToLower(znak) == char.ToLower(szukanyZnak))
                    licznik++;
            }

            Console.WriteLine("Znak '" + szukanyZnak + "' wystepuje " + licznik + " razy.");
        }
    }
}