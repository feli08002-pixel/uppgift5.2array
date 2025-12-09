using System;

namespace uppgift5._2array
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur många heltal vill du mata in?");
            int antal = int.Parse(Console.ReadLine());
            int[] heltal = new int[antal];
            Console.WriteLine("Skriv" + antal + "heltal");

            for (int i = 0; i < heltal.Length; i++)
            {

                heltal[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine();
            Console.WriteLine("Dessa tal är de du skrev in");

            for (int i = 0; i < heltal.Length; i++)
            {
                Console.WriteLine($"Tal {i + 1}: {heltal[i]}");
            }

        }
    }
}
