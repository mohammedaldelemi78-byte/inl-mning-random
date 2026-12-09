using System;
namespace inlämning_2
{
    class Program
    {
        static void Main(string[]arges)
        {
            
            Console.WriteLine("hur många färger vill du ha?");
            int antal = int.Parse(Console.ReadLine());
            string[] färg = { "gul", "grön", "blå", " rosa", "lilla", "röd", "svart", "vit", "orange", "grå" };
            Random slump = new Random();
            for (int i = 0; i < antal; i++)
            {
                Console.WriteLine("färg nummer " + (i+1) + ": "+ färg[slump.Next(0,10)]);
            }
        }
    }
}