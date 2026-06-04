using System;
using System.Collections.Generic;

namespace Count_Symbols
{
    class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------------------------
            // DUMMY INPUT STRING (instead of Console.ReadLine)
            // -------------------------------------------------
            string line = "abracadabra";

            // SortedDictionary keeps keys in alphabetical order
            // Key   = character (symbol)
            // Value = number of occurrences
            SortedDictionary<char, int> result = new SortedDictionary<char, int>();

            // -------------------------------------------------
            // COUNT EACH CHARACTER
            // -------------------------------------------------
            foreach (char item in line)
            {
                if (result.ContainsKey(item))
                {
                    result[item]++; // increment existing count
                }
                else
                {
                    result[item] = 1; // first occurrence
                }
            }

            // -------------------------------------------------
            // PRINT RESULTS (sorted by character automatically)
            // -------------------------------------------------
            foreach (var symbol in result)
            {
                Console.WriteLine($"{symbol.Key}: {symbol.Value} time/s");
            }
        }
    }
}