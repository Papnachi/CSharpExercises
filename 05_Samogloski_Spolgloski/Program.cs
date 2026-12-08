using System;

namespace SamogloskiSpolgloski
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Podaj tekst: ");
            string tekst = (Console.ReadLine() ?? "").ToLower();

            string samogloski = "aąeęiouóy";
            int liczbaSamoglosek = 0;
            int liczbaSpolglosek = 0;

            foreach (char znak in tekst)
            {
                if (char.IsLetter(znak))
                {
                    if (samogloski.Contains(znak))
                        liczbaSamoglosek++;
                    else
                        liczbaSpolglosek++;
                }
            }

            Console.WriteLine("Samogloski: " + liczbaSamoglosek);
            Console.WriteLine("Spolgloski: " + liczbaSpolglosek);
        }
    }
}