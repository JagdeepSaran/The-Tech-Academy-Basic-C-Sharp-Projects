using System;

namespace ConsoleApplicationAssignment
{
    internal class Program
    {
        static void Main()
        {
            // 1. Take input & multiply by 50
            Console.WriteLine("Enter a number:");
            int num1 = Convert.ToInt32(Console.ReadLine()); // Convert input to integer
            int result1 = num1 * 50;
            Console.WriteLine("Number multiplied by 50 = " + result1);

            // 2. Add 25 to input
            Console.WriteLine("Enter another number:");
            int num2 = Convert.ToInt32(Console.ReadLine());
            int result2 = num2 + 25;
            Console.WriteLine("Number + 25 = " + result2);

            // 3. Divide input by 12.5
            Console.WriteLine("Enter another number:");
            double num3 = Convert.ToDouble(Console.ReadLine());
            double result3 = num3 / 12.5;
            Console.WriteLine("Number divided by 12.5 = " + result3);

            // 4. Compare if user input is greater than 50
            Console.WriteLine("Enter another number:");
            int num4 = Convert.ToInt32(Console.ReadLine());
            bool isGreater = num4 > 50;
            Console.WriteLine("Is the number greater than 50? " + isGreater);

            // 5. Divide by 7 & print remainder (modulus %)
            Console.WriteLine("Enter another number:");
            int num5 = Convert.ToInt32(Console.ReadLine());
            int remainder = num5 % 7;
            Console.WriteLine("Remainder when divided by 7 = " + remainder);

            // Pause so screen stays open
            Console.ReadLine();
        }
    }
}