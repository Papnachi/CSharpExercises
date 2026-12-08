using System;

namespace Palindrom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Podaj slowo lub tekst: ");
            string tekst = Console.ReadLine() ?? "";

            string oczyszczony = "";
            foreach (char znak in tekst.ToLower())
            {
                if (char.IsLetterOrDigit(znak))
                    oczyszczony += znak;
            }

            char[] znaki = oczyszczony.ToCharArray();
            Array.Reverse(znaki);
            string odwrocony = new string(znaki);

            if (oczyszczony == odwrocony)
                Console.WriteLine("Podany tekst jest palindromem.");
            else
                Console.WriteLine("Podany tekst nie jest palindromem.");
        }
    }
}