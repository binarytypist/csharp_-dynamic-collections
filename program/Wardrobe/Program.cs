using System;
using System.Collections.Generic;

namespace Wardrobe
{
    class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------------------------
            // DUMMY INPUT DATA
            // Format: "Color -> item1,item2,item3"
            // -------------------------------------------------
            string[] inputData =
            {
                "Blue -> dress,jeans,hat",
                "Red -> shirt,hat",
                "Blue -> dress,skirt",
                "Green -> jacket,jeans"
            };

            // -------------------------------------------------
            // SEARCH QUERY (color + clothing item)
            // -------------------------------------------------
            string searchedColor = "Blue";
            string searchedType = "hat";

            // -------------------------------------------------
            // DATA STRUCTURE:
            // Color -> (Clothing Item -> Count)
            // -------------------------------------------------
            Dictionary<string, Dictionary<string, int>> wardrobe =
                new Dictionary<string, Dictionary<string, int>>();

            // -------------------------------------------------
            // BUILD WARDROBE DATABASE
            // -------------------------------------------------
            foreach (var line in inputData)
            {
                string[] first = line.Split(" -> ");
                string color = first[0];
                string[] items = first[1].Split(",", StringSplitOptions.RemoveEmptyEntries);

                foreach (var item in items)
                {
                    if (!wardrobe.ContainsKey(color))
                    {
                        wardrobe[color] = new Dictionary<string, int>();
                    }

                    if (!wardrobe[color].ContainsKey(item))
                    {
                        wardrobe[color][item] = 0;
                    }

                    wardrobe[color][item]++;
                }
            }

            // -------------------------------------------------
            // OUTPUT RESULT
            // -------------------------------------------------
            foreach (var color in wardrobe)
            {
                Console.WriteLine($"{color.Key} clothes:");

                foreach (var item in color.Value)
                {
                    if (color.Key == searchedColor && item.Key == searchedType)
                    {
                        Console.WriteLine($"* {item.Key} - {item.Value} (found!)");
                    }
                    else
                    {
                        Console.WriteLine($"* {item.Key} - {item.Value}");
                    }
                }
            }
        }
    }
}