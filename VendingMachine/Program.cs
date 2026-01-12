using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendingMachine
{
    internal class Program
    {
            static void Main(string[] args)
            {
                endingMachine machine = new endingMachine();

                Console.WriteLine("---------------------------------");
                Console.WriteLine("=== Automatic Vending Machine ===");
                Console.WriteLine("---------------------------------");
                Console.WriteLine("1. Black Coffee");
                Console.WriteLine("2. Mocha");
                Console.WriteLine("3. Latte");
                Console.WriteLine("4. Chocolate");
                Console.WriteLine("Please select a drink (1-4):");
                Console.WriteLine("---------------------------------");

                int choice = int.Parse(Console.ReadLine());
                machine.MakeDrink(choice);

                Console.ReadKey();

            }
    }
}


    

