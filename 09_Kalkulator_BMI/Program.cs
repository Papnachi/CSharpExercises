using System;

namespace KalkulatorBMI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Podaj wage w kilogramach: ");
            if (!double.TryParse(Console.ReadLine(), out double waga) || waga <= 0)
            {
                Console.WriteLine("Podaj poprawna wage.");
                return;
            }

            Console.Write("Podaj wzrost w metrach (np. 1,75): ");
            if (!double.TryParse(Console.ReadLine(), out double wzrost) || wzrost <= 0)
            {
                Console.WriteLine("Podaj poprawny wzrost.");
                return;
            }

            double bmi = waga / (wzrost * wzrost);
            Console.WriteLine("Wynik BMI: " + bmi.ToString("F2"));
            Console.WriteLine("BMI to tylko wskaznik orientacyjny. U osob ponizej 18 lat");
            Console.WriteLine("interpretacja wymaga uwzglednienia wieku i rozwoju,");
            Console.WriteLine("dlatego sam wynik nie sluzy do oceny zdrowia.");
        }
    }
}