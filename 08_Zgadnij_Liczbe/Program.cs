using System;

namespace ZgadnijLiczbe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random losowanie = new Random();
            int wylosowanaLiczba = losowanie.Next(1, 101);
            int proby = 0;
            int strzal = 0;

            Console.WriteLine("Zgadnij liczbe od 1 do 100!");

            while (strzal != wylosowanaLiczba)
            {
                Console.Write("Twoj strzal: ");
                if (!int.TryParse(Console.ReadLine(), out strzal))
                {
                    Console.WriteLine("Wpisz poprawna liczbe.");
                    continue;
                }

                proby++;

                if (strzal < wylosowanaLiczba)
                    Console.WriteLine("Za malo!");
                else if (strzal > wylosowanaLiczba)
                    Console.WriteLine("Za duzo!");
                else
                    Console.WriteLine("Brawo! Zgadles za " + proby + " razem.");
            }
        }
    }
}