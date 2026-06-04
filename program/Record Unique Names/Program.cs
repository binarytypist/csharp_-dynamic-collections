using System;
using System.Collections.Generic;

namespace Record_Unique_Names
{
    class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------------------------
            // DUMMY INPUT DATA
            // Simulates user-entered names
            // -------------------------------------------------
            string[] inputNames =
            {
                "Alice",
                "Bob",
                "Alice",
                "John",
                "Bob",
                "Maria"
            };

            // HashSet automatically ensures:
            // - No duplicates
            // - Fast lookup and insertion
            HashSet<string> set = new HashSet<string>();

            // -------------------------------------------------
            // ADD NAMES TO SET
            // -------------------------------------------------
            foreach (var name in inputNames)
            {
                set.Add(name); // duplicates are ignored automatically
            }

            // -------------------------------------------------
            // OUTPUT RESULT
            // -------------------------------------------------
            Console.WriteLine("Unique names:");

            foreach (var name in set)
            {
                Console.WriteLine(name);
            }
        }
    }
}