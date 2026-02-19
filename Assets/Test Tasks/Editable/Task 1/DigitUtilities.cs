using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GamigoAssessment
{
    /// <summary>
    /// Utility class for numeric operations. 
    /// Optimized for high-frequency calls by avoiding heap allocations.
    /// </summary>
    public static class DigitUtilities
    {
        /// <summary>
        /// Returns true if all digits in the base 10 representation of the number are unique.
        /// Example: 123 -> true, 122 -> false.
        /// </summary>
        /// <param name="value">The unsigned integer to check.</param>
        /// <returns>True if no digits repeat, otherwise false.</returns>
        public static bool AllDigitsUnique(uint value)
        {
            // Performance optimization: 0-9 are always unique.
            if (value < 10) return true;

            // Use a bitmask to track seen digits (0-9).
            // A 32-bit integer has more than enough bits for 10 possible digits.
            int seenMask = 0;

            while (value > 0)
            {
                // Extract the rightmost digit using the remainder operator.
                int digit = (int)(value % 10);

                // Create a bit flag for this digit (e.g., if digit is 3, bit is 1000 in binary).
                int bit = 1 << digit;

                // If the bitwise AND is not zero, we've already seen this digit.
                if ((seenMask & bit) != 0)
                {
                    return false;
                }

                // Add this digit to our 'seen' mask.
                seenMask |= bit;

                // Remove the rightmost digit for the next iteration.
                value /= 10;
            }

            return true;
        }
    }
}