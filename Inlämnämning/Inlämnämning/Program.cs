using System;
namespace inlämning
{
    class program
    {
       static void Main(string[] arges)

        {
            Console.WriteLine("hur många spelare vill du ha");
            int spelare = int.Parse(Console.ReadLine());
            Random slump = new Random();
            int högst = -1;
            int vinnare = 0;
            for (int i = 0; i < spelare; i++)
            {
                int antal = slump.Next(1, 100);
                Console.WriteLine("spelare "  + (i+ 1) + "fick " + antal + " poäng");

                if( antal>högst)
                {
                    högst = antal;
                    vinnare = i +1 ;
                }
            }
            Console.WriteLine("högst poäng fick spelare nummer " + vinnare + " med " + högst);
        }

    }
}
