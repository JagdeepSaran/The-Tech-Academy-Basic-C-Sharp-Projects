using System;

namespace PackageExpressBranching
{
    internal class Program
    {
        static void Main()
        {
            // Program greeting
            Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

            // Ask for package weight
            Console.Write("Please enter the package weight: ");
            double weight = Convert.ToDouble(Console.ReadLine()); // convert input to number

            // If weight greater than 50, show error and exit
            if (weight > 50)
            {
                Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
                Console.ReadLine();
                return; // program ends here
            }

            // Ask for width
            Console.Write("Please enter the package width: ");
            double width = Convert.ToDouble(Console.ReadLine());

            // Ask for height
            Console.Write("Please enter the package height: ");
            double height = Convert.ToDouble(Console.ReadLine());

            // Ask for length
            Console.Write("Please enter the package length: ");
            double length = Convert.ToDouble(Console.ReadLine());

            // Add all dimensions
            double dimensionTotal = width + height + length;

            // If total dimensions > 50 → error and exit
            if (dimensionTotal > 50)
            {
                Console.WriteLine("Package too big to be shipped via Package Express.");
                Console.ReadLine();
                return;
            }

            // Calculate shipping cost
            // Multiply dimensions → multiply by weight → divide by 100
            double quote = (width * height * length * weight) / 100;

            // Display result formatted as dollar amount
            Console.WriteLine("Your estimated total for shipping this package is: $" + quote);
            Console.WriteLine("Thank you!");

            Console.ReadLine(); // prevent auto-exit
        }
    }
}