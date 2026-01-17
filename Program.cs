using System;

namespace DiceSimulator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the dice throwing simulator!");

            // Get number of rolls from user
            int numberOfRolls = GetNumberOfRolls();

            // Create dice roller and simulate rolls
            DiceRoller diceRoller = new DiceRoller();
            int[] results = diceRoller.SimulateRolls(numberOfRolls);

            // Display results
            DisplayResults(results, numberOfRolls);

            Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
        }

        /// <summary>
        /// Gets the number of dice rolls from the user
        /// </summary>
        /// <returns>The number of rolls to simulate</returns>
        static int GetNumberOfRolls()
        {
            int numberOfRolls;
            bool validInput = false;

            do
            {
                Console.Write("How many dice rolls would you like to simulate? ");
                string? input = Console.ReadLine();

                if (int.TryParse(input, out numberOfRolls) && numberOfRolls > 0)
                {
                    validInput = true;
                }
                else
                {
                    Console.WriteLine("Please enter a valid positive integer.");
                }
            } while (!validInput);

            return numberOfRolls;
        }

        /// <summary>
        /// Displays the histogram of dice roll results
        /// </summary>
        /// <param name="results">Array containing the count for each sum (2-12)</param>
        /// <param name="totalRolls">Total number of rolls</param>
        static void DisplayResults(int[] results, int totalRolls)
        {
            Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine($"Total number of rolls = {totalRolls}.\n");

            // Display histogram for sums 2-12
            for (int i = 0; i < results.Length; i++)
            {
                int sum = i + 2; // Convert index to sum (0->2, 1->3, ..., 10->12)
                int count = results[i];
                
                // Calculate percentage and number of asterisks (each * = 1%)
                double percentage = (double)count / totalRolls * 100;
                int asterisks = (int)Math.Round(percentage);

                // Print the sum and asterisks
                Console.Write($"{sum}: ");
                for (int j = 0; j < asterisks; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}
