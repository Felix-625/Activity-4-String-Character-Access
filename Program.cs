using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String_Character_Acces
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = new string[3];

            Console.WriteLine("Enter 3 Names:");

            for (int i = 0; i < 3; i++)
            {
                Console.Write($"Name #{i + 1}: ");
                names[i] = Console.ReadLine();
            }

            Console.WriteLine("-------------------------------------------------");

            foreach (string name in names)
            {
                if (string.IsNullOrEmpty(name))
                {
                    Console.WriteLine("Please enter a name");
                    continue;
                }

                char firstletter = name[0];
                char lastletter = name[name.Length - 1];

                Console.WriteLine($"\nOriginal name: {name}");
                Console.WriteLine($"\nFirst Letter: {firstletter}");
                Console.WriteLine($"\nLast Letter: {lastletter}");
                Console.WriteLine($"\nUpper case name: {name.ToUpper()}");
                    
            }


           
        }
    }
}
