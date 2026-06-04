using System;
using System.Collections.Generic;

namespace Even_Times
{
    class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------------------------
            // DUMMY INPUT DATA (instead of Console.ReadLine)
            // First value = number of elements
            // -------------------------------------------------
            int[] inputNumbers = { 1, 2, 3, 2, 3, 2, 4, 4 };

            // Dictionary:
            // Key   = number
            // Value = how many times it appears
            Dictionary<int, int> result = new Dictionary<int, int>();

            // -------------------------------------------------
            // COUNT OCCURRENCES
            // -------------------------------------------------
            foreach (int num in inputNumbers)
            {
                if (result.ContainsKey(num))
                {
                    result[num]++;
                }
                else
                {
                    result[num] = 1;
                }
            }

            // -------------------------------------------------
            // FIND FIRST NUMBER WITH EVEN OCCURRENCES
            // -------------------------------------------------
            foreach (var item in result)
            {
                if (item.Value % 2 == 0)
                {
                    Console.WriteLine(item.Key);
                    break;
                }
            }
        }
    }
}