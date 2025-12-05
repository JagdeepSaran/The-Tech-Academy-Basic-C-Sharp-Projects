using System;

namespace AnonymousIncomeComparison
{
    internal class Program
    {
        static void Main()
        {
            // Print program header
            Console.WriteLine("Anonymous Income Comparison Program");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("");

            // ***** Person 1 details *****
            Console.WriteLine("Person 1");

            // Ask hourly rate
            Console.Write("Hourly Rate? ");
            double rate1 = Convert.ToDouble(Console.ReadLine()); // store rate

            // Ask hours
            Console.Write("Hours worked per week? ");
            double hours1 = Convert.ToDouble(Console.ReadLine()); // store hours

            // Calculate annual salary: hourly rate * hours per week * 52 weeks
            double annualSalary1 = rate1 * hours1 * 52;

            Console.WriteLine("Annual salary of Person 1: " + annualSalary1);
            Console.WriteLine("");


            // ***** Person 2 details *****
            Console.WriteLine("Person 2");

            Console.Write("Hourly Rate? ");
            double rate2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Hours worked per week? ");
            double hours2 = Convert.ToDouble(Console.ReadLine());

            double annualSalary2 = rate2 * hours2 * 52;

            Console.WriteLine("Annual salary of Person 2: " + annualSalary2);
            Console.WriteLine("");


            // ***** Salary Comparison *****
            bool person1MakesMore = annualSalary1 > annualSalary2;

            Console.WriteLine("Person 1 makes more money than Person 2: " + person1MakesMore);

            // Prevent program from closing immediately
            Console.ReadLine();
        }
    }
}