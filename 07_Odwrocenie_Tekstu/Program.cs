using System;

namespace OdwrocenieTekstu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Podaj tekst: ");
            string tekst = Console.ReadLine() ?? "";

            char[] znaki = tekst.ToCharArray();
            Array.Reverse(znaki);

            string odwrocony = new string(znaki);
            Console.WriteLine("Odwrocony tekst: " + odwrocony);
        }
    }
}