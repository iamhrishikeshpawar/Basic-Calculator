using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;


namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the calculator");

            int num1;
            int num2;
            string operation;
            int result = 0;

            Console.WriteLine("Enter number 1");
            num1 =  Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter number 2");
            num2 = Convert.ToInt32(Console.ReadLine());

            
            
            Console.WriteLine("Enter the operator - A for add; S for sub; M for multiply; D for Division");
            operation = Console.ReadLine();
           

            if (operation == "A") 
            {
                result = num1 + num2;
            }
            else if (operation == "S")
            {
                result = num1 - num2;
            }
            else if (operation == "M")
            {
                result = num1 * num2;
            }
            else if (operation == "D")
            {
                result = num1 / num2;
            }
            else
            {
                Console.WriteLine("Invalid input");
            }

            Console.WriteLine("Result is : "+ result);
            Console.ReadLine();
        }
    }
}