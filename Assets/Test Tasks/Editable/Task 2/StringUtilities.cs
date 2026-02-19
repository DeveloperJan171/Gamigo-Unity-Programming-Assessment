using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;

namespace GamigoAssessment
{
    /// <summary>
    /// Utility for specialized string sorting.
    /// Optimized for long strings by using frequency mapping instead of comparison-based sorting.
    /// </summary>
    public static class StringUtilities
    {
        /// <summary>
        /// Sorts an input string based on a custom sort order defined by another string.
        /// </summary>
        /// <param name="input">The string to be sorted.</param>
        /// <param name="sortOrder">The string defining the priority of characters.</param>
        /// <returns>A new string sorted to the custom order.</returns>
        public static string SortLetters(string input, string sortOrder)
        {
            // Boundary checks for safety in a large codebase
            if (string.IsNullOrEmpty(input)) return string.Empty;
            if (string.IsNullOrEmpty(sortOrder)) return input;

            // 1. Count frequencies of each character in the input string.
            // This is O(n) where n is input length.
            Dictionary<char, int> charCounts = new Dictionary<char, int>();
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (charCounts.ContainsKey(c))
                    charCounts[c]++;
                else
                    charCounts[c] = 1;
            }

            // 2. Rebuild the string based on the sortOrder.
            // Using StringBuilder with initial capacity prevents memory re-allocations (GC pressure).
            StringBuilder result = new StringBuilder(input.Length);

            for (int i = 0; i < sortOrder.Length; i++)
            {
                char targetChar = sortOrder[i];
                if (charCounts.TryGetValue(targetChar, out int count))
                {
                    // Append the character as many times as it appeared in the input.
                    for (int j = 0; j < count; j++)
                    {
                        result.Append(targetChar);
                    }
                }
            }

            return result.ToString();
        }
    }
}