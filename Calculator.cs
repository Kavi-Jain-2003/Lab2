using Lab2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    internal class Calculator
    {
        public int Add(int a, int b)
        {
            return a + b;
        }

        public float Add(float a, float b)
        {
            return a + b;
        }

        public double Add(double a, double b, double c)
        {
            return a + b + c;
        }
    }
        internal class CalculatorExample
    {  
        internal static void Run()
        {
            Calculator calc = new Calculator();

            Console.WriteLine("Add(int, int): " + calc.Add(5, 10));
            Console.WriteLine("Add(float, float): " + calc.Add(5.5f, 2.3f));
            Console.WriteLine("Add(double, double, double): " + calc.Add(1.2, 3.4, 5.6));
        }
    }
}
