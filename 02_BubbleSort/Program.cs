using System;

namespace BubbleSort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] liczby = { 7, 3, 9, 1, 5, 2 };

            Console.WriteLine("Liczby przed sortowaniem:");
            WypiszTablice(liczby);

            Console.WriteLine("\nSortowanie rosnaco:");
            int[] rosnaco = (int[])liczby.Clone();
            SortujBubbleSort(rosnaco, true);
            WypiszTablice(rosnaco);

            Console.WriteLine("\nSortowanie malejaco:");
            int[] malejaco = (int[])liczby.Clone();
            SortujBubbleSort(malejaco, false);
            WypiszTablice(malejaco);
        }

        private static void SortujBubbleSort(int[] tablica, bool rosnaco)
        {
            for (int i = 0; i < tablica.Length - 1; i++)
            {
                for (int j = 0; j < tablica.Length - 1 - i; j++)
                {
                    bool zamien = rosnaco
                        ? tablica[j] > tablica[j + 1]
                        : tablica[j] < tablica[j + 1];

                    if (zamien)
                    {
                        int pomocnicza = tablica[j];
                        tablica[j] = tablica[j + 1];
                        tablica[j + 1] = pomocnicza;
                    }
                }
            }
        }

        private static void WypiszTablice(int[] tablica)
        {
            foreach (int liczba in tablica)
                Console.Write(liczba + " ");

            Console.WriteLine();
        }
    }
}