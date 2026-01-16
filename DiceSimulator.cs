using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Mission2Assignment
{
    internal class DiceSimulator
    {
        private Random random;

        public DiceSimulator()
        {
            // Initialize Random object once
            random = new Random();
        }

        public int[] SimulateRolls(int numberOfRolls)
        {
            // Create array to store counts for sums 2-12
            // Using array of size 11: index 0 = sum of 2, index 1 = sum of 3, etc.
            int[] rollCounts = new int[11];

            // Loop through the number of rolls
            for (int i = 0; i < numberOfRolls; i++)
            {
               
                int die1 = random.Next(1, 7);

                int die2 = random.Next(1, 7);

                int sum = die1 + die2;

                rollCounts[sum - 2] ++;
            }

            // Return the array with all the counts
            return rollCounts;
        }
    }
}
