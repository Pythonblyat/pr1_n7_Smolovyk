using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr1_n7_Smolovyk
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Smolovyk Daniil");
            Console.WriteLine("Enter a number(1000-9999):");
            int num = int.Parse(Console.ReadLine());
            int a = num / 100;
            int b = (num / 10);
            int c = (num / 1);
            Console.WriteLine($"\n Число {num} має {a} сотень , {b} десятків , {c} одиниць");

        }
    }
}
