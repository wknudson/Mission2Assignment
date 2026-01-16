using Mission2Assignment;
using System;

namespace DiceRollingSimulator
{
    class Program
    {
        static void Main(string[] args)
        {
            // Display welcome message
            Console.WriteLine("Welcome to the dice throwing simulator!");

            // Get user input for number of rolls
            Console.WriteLine("How many dice rolls would you like to simulate?");
            int numberOfRolls = int.Parse(Console.ReadLine());

            // Create instance of DiceSimulator
            DiceSimulator simulator = new DiceSimulator();

            // Call SimulateRolls and get the results array
            int[] results = simulator.SimulateRolls(numberOfRolls);

            // Display results header
            Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine($"Total number of rolls = {numberOfRolls}.\n");

            // Loop through sums 2-12 and display
            for (int sum = 2; sum <= 12; sum++)
            {
      
                int count = results[sum - 2];

                int percentage = (int)Math.Round((double)count / numberOfRolls * 100);

                string asterisks = new string('*', percentage);

                Console.WriteLine($"{sum}: {asterisks}");
            }

            // Display goodbye message
            Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");
        }
    }
}