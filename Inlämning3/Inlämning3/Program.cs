using System;
namespace inlämning_3
{
    class Program
    {
        static void Main(string[]arges)
        {
            Console.WriteLine("hur många dagar vill du simulera");
            int dagar = int.Parse(Console.ReadLine());
            Random slump = new Random();
            int[] grader = new int[dagar];
            int tot= 0;
            for(int i=0;i<dagar; i++ )
            {
                grader[i] = slump.Next(-20,41);
                tot = tot + grader[i];
                Console.WriteLine("dagnummer " + (i+1) + ": " + grader[i]);
            
            }

            Console.WriteLine("genomsittliga " + (tot/dagar));
        }

    }
}

