using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace simplecalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write(" Enter your First number for calculation: ");
            double num1 = double.Parse(Console.ReadLine());

            Console.Write(" Pick an operator'+, -, /, *': ");
            string opertaors = Console.ReadLine();

            Console.Write(" Enter your Second number for calculation: ");
            double num2 = double.Parse(Console.ReadLine());

            double result = 0;

            switch (opertaors)
            {
                case "+":
                    result = num1 + num2;
                    Console.WriteLine($"{num1} + {num2} = {result} ");
                    break;

                case "-":
                    result = num1 - num2;
                    Console.WriteLine($"{num2} - {num1} = {result} ");
                    break;

                case "/":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Invalid input, can't divide by zero");

                    }
                    else
                    {
                        result = num2 / num1;
                        Console.WriteLine($"{num2} / {num1} = {result} ");
                    }
                    break;

                case "*":
                    result = num1 * num2;
                    Console.WriteLine($"{num2} * {num1} = {result} ");
                    break;

                default:
                    Console.WriteLine("Invalid Operator inputted  ");
                    break;

            }
                    while (true)
                    {

                        Console.Write(" Do you want to calculate again?(yes/no): ");
                        string answer = Console.ReadLine();


                        if (answer != "yes")
                        {

                            Console.WriteLine("Goodbye!!!!");
                         break;
                        }
                        

                    }
            
                    

            
        }

    }
}
