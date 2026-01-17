using System;

namespace DiceSimulator
{
    /// <summary>
    /// Class responsible for simulating dice rolls
    /// </summary>
    public class DiceRoller
    {
        private Random random;

        public DiceRoller()
        {
            random = new Random();
        }

        /// <summary>
        /// Simulates rolling two 6-sided dice for the specified number of times
        /// </summary>
        /// <param name="numberOfRolls">The number of times to roll the dice</param>
        /// <returns>An array where index represents the sum (2-12) and value represents the count</returns>
        public int[] SimulateRolls(int numberOfRolls)
        {
            // Array to store results: indices 0-10 represent sums 2-12
            // We'll use indices 0-10 to represent sums 2-12
            int[] results = new int[11]; // 0-10 indices for sums 2-12

            for (int i = 0; i < numberOfRolls; i++)
            {
                // Roll two 6-sided dice
                int die1 = random.Next(1, 7); // 1-6
                int die2 = random.Next(1, 7); // 1-6
                int sum = die1 + die2; // Sum will be 2-12

                // Increment the count for this sum
                // Sum 2 is at index 0, sum 3 is at index 1, ..., sum 12 is at index 10
                results[sum - 2]++;
            }

            return results;
        }
    }
}
