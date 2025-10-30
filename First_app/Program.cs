using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace First_app
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "Rafsan Jani";
            string city = "Dhaka";
            string favouriteFood = "Alu Vorta";

            int birthYear = 1997;
            int currentYear = 2025;

            int age= currentYear - birthYear;

            Console.WriteLine("My name is " + name);
            Console.WriteLine("I live in: " + city);
            Console.WriteLine("My favourite food is:" +favouriteFood);
            Console.WriteLine("My age is :" + age);

            Console.ReadKey();
        }
    }
}
