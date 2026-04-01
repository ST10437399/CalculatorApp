using System;
using System.Globalization; 

namespace PoolCalculatorApp
{
    class Program
    {
        
        public static void Main(string[] args)
        {
            // Prompt the user to enter the pool name
            Console.Write("Which pool are you interested in? ");
            string poolName = Console.ReadLine();

            Console.Write("What is its Length? ");
            double length = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("What is its Width? ");
            double width = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine();

            // Call the method to display the perimeter result
            DisplayPerimeter(poolName, length, width);

            // Call the method to calculate the area and capture the return value
            double area = CalculateArea(length, width);
            Console.WriteLine($"and its Area is {area} square meters");

           
            Console.ReadLine();
        }

        // Method to calculate and immediately display the perimeter
        static void DisplayPerimeter(string name, double length, double width)
        {
            double perimeter = 2 * (length + width);
            Console.Write($"The Perimeter of {name} is {perimeter} meters, ");
        }

        // Method to calculate the area and return the result to the caller
        static double CalculateArea(double length, double width)
        {
            return length * width;
        }
    }
}