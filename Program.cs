using System;

namespace Star_Drops
{
    class Program
    {
        static void Main()
        {
           string? i = "";
           while (i != "exit")
            {
                Console.WriteLine("Scrie exit daca vrei sa iesi ");
                i = Console.ReadLine();
            }
        }
    }
}