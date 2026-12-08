using System;

namespace SilniaFibonacci
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Podaj nieujemna liczbe n (0-20): ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n < 0 || n > 20)
            {
                Console.WriteLine("Podaj liczbe calkowita od 0 do 20.");
                return;
            }

            Console.WriteLine("\nSilnia:");
            Console.WriteLine("Iteracyjnie: " + SilniaIteracyjnie(n));
            Console.WriteLine("Rekurencyjnie: " + SilniaRekurencyjnie(n));

            Console.WriteLine("\n" + n + " wyraz ciagu Fibonacciego:");
            Console.WriteLine("Iteracyjnie: " + FibonacciIteracyjnie(n));
            Console.WriteLine("Rekurencyjnie: " + FibonacciRekurencyjnie(n));
        }

        private static long SilniaIteracyjnie(int n)
        {
            long wynik = 1;
            for (int i = 2; i <= n; i++)
                wynik *= i;
            return wynik;
        }

        private static long SilniaRekurencyjnie(int n)
        {
            if (n <= 1) return 1;
            return n * SilniaRekurencyjnie(n - 1);
        }

        private static long FibonacciIteracyjnie(int n)
        {
            if (n <= 1) return n;

            long a = 0, b = 1;
            for (int i = 2; i <= n; i++)
            {
                long nastepny = a + b;
                a = b;
                b = nastepny;
            }
            return b;
        }

        private static long FibonacciRekurencyjnie(int n)
        {
            if (n <= 1) return n;
            return FibonacciRekurencyjnie(n - 1) + FibonacciRekurencyjnie(n - 2);
        }
    }
}