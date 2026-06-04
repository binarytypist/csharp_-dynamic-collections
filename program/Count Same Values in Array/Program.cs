using System;
using System.Collections.Generic;

namespace Count_Same_Values_in_Array
{
    class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------------------------
            // DUMMY INPUT DATA (instead of Console.ReadLine)
            // -------------------------------------------------
            string[] nums = { "1", "2", "1", "3", "2", "1", "4", "2" };

            // Dictionary:
            // Key   = number (as string)
            // Value = how many times it appears
            Dictionary<string, int> counter = new Dictionary<string, int>();

            // -------------------------------------------------
            // COUNT OCCURRENCES
            // -------------------------------------------------
            foreach (var number in nums)
            {
                if (counter.ContainsKey(number))
                {
                    counter[number]++; // increment existing count
                }
                else
                {
                    counter[number] = 1; // first occurrence
                }
            }

            // -------------------------------------------------
            // PRINT RESULTS
            // -------------------------------------------------
            foreach (var item in counter)
            {
                Console.WriteLine($"{item.Key} - {item.Value} times");
            }
        }
    }
}