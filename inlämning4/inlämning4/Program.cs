using System;
namespace Inlämning_4
{
    class Program
    {
        static void Main(string[]arges)
        {
            Console.WriteLine("hur många lottor som ska dras");
            int lottor = int.Parse(Console.ReadLine());
            Random slump = new Random();
            int[] nummer = new int[lottor];

            for(int i=0; i<lottor; i++)
            {
                nummer[i] = slump.Next(1, 1001);
                for(int j= 0; j<i; j++)
                {
                    if (nummer[i] ==nummer[j])
                    {
                        i--;


                    }
                }
             
            }
            for(int i=0;i<lottor;i++)
            {
                Console.WriteLine(nummer[i]);
            }
        }
    }
}
