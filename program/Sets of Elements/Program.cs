using System;
using System.Collections.Generic;
using System.Linq;

namespace Sets_of_Elements
{
    class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------------------------
            // DUMMY INPUT DATA
            // arr[0] = count of first set
            // arr[1] = count of second set
            // -------------------------------------------------
            int[] arr = { 5, 4 };

            // -------------------------------------------------
            // DUMMY SET DATA
            // -------------------------------------------------
            int[] firstSetInput = { 1, 2, 3, 4, 5 };
            int[] secondSetInput = { 3, 4, 5, 6 };

            // HashSet ensures uniqueness automatically
            HashSet<int> main = new HashSet<int>();
            HashSet<int> secondary = new HashSet<int>();

            // -------------------------------------------------
            // FILL FIRST SET
            // -------------------------------------------------
            for (int i = 0; i < arr[0]; i++)
            {
                main.Add(firstSetInput[i]);
            }

            // -------------------------------------------------
            // FILL SECOND SET
            // -------------------------------------------------
            for (int i = 0; i < arr[1]; i++)
            {
                secondary.Add(secondSetInput[i]);
            }

            // -------------------------------------------------
            // FIND INTERSECTION
            // (common elements in both sets)
            // -------------------------------------------------
            main.IntersectWith(secondary);

            // -------------------------------------------------
            // OUTPUT RESULT
            // -------------------------------------------------
            Console.WriteLine(string.Join(" ", main));
        }
    }
}