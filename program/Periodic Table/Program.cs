using System;
using System.Collections.Generic;

namespace Periodic_Table
{
    class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------------------------
            // DUMMY INPUT DATA
            // Each row simulates a laboratory input line
            // containing chemical elements
            // -------------------------------------------------
            string[] inputLines =
            {
                "H He Li Be",
                "C N O",
                "Na Mg Al",
                "O H C"
            };

            // SortedSet:
            // - removes duplicates automatically
            // - keeps elements in sorted order (A → Z)
            SortedSet<string> elements = new SortedSet<string>();

            // -------------------------------------------------
            // PROCESS INPUT DATA
            // -------------------------------------------------
            foreach (var line in inputLines)
            {
                string[] operations = line.Split(" ", StringSplitOptions.RemoveEmptyEntries);

                foreach (var element in operations)
                {
                    // Add automatically ignores duplicates
                    elements.Add(element);
                }
            }

            // -------------------------------------------------
            // OUTPUT RESULT
            // -------------------------------------------------
            Console.WriteLine(string.Join(" ", elements));
        }
    }
}