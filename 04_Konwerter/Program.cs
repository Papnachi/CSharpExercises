using System;

namespace Konwerter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("KONWERTER");
            Console.WriteLine("1 - Celsjusz na Fahrenheit");
            Console.WriteLine("2 - Fahrenheit na Celsjusz");
            Console.WriteLine("3 - PLN na EUR");
            Console.WriteLine("4 - EUR na PLN");
            Console.Write("Wybierz opcje: ");

            if (!int.TryParse(Console.ReadLine(), out int wybor) || wybor < 1 || wybor > 4)
            {
                Console.WriteLine("Nieprawidlowy wybor.");
                return;
            }

            Console.Write("Podaj wartosc: ");
            if (!double.TryParse(Console.ReadLine(), out double wartosc))
            {
                Console.WriteLine("Nieprawidlowa wartosc.");
                return;
            }

            double wynik = 0;
            string jednostka = "";

            switch (wybor)
            {
                case 1:
                    wynik = wartosc * 9 / 5 + 32;
                    jednostka = " F";
                    break;
                case 2:
                    wynik = (wartosc - 32) * 5 / 9;
                    jednostka = " C";
                    break;
                case 3:
                    wynik = wartosc / 4.30; // Przykladowy kurs, zmien wedlug aktualnego kursu.
                    jednostka = " EUR";
                    break;
                case 4:
                    wynik = wartosc * 4.30; // Przykladowy kurs, zmien wedlug aktualnego kursu.
                    jednostka = " PLN";
                    break;
            }

            Console.WriteLine("Wynik: " + wynik.ToString("F2") + jednostka);
            Console.WriteLine("Uwaga: kurs 1 EUR = 4,30 PLN jest przykladowy.");
        }
    }
}