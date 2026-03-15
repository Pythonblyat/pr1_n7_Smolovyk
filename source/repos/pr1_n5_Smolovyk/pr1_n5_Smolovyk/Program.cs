using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr1_n5_Smolovyk
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Smolovyk Daniil");
            Console.WriteLine("number_a:");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("number_b:");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine($"\nДо обміну: a = {a}, b = {b}");
            a = a + b;
            b = a - b;
            a = a - b;
            Console.WriteLine($"Після обміну: a = {a}, b = {b}");
        }
    }
}
