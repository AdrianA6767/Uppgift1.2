using System;

namespace Uppgift
{
     class Program
    {
        static void Main(string[] args)
        {
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.Blue;
            Console.Clear();
            Console.WriteLine("Ett allvarligt fel har inträffat, programmet måste avslutas.");
            Console.ReadKey();
        }
    }
}
