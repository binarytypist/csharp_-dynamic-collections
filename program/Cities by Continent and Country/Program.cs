using System;
using System.Collections.Generic;

namespace Cities_by_Continent_and_Country
{
    class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------------------------
            // DUMMY INPUT DATA
            // Format: "Continent Country City"
            // -------------------------------------------------
            string[] inputData =
            {
                "Europe Bulgaria Sofia",
                "Europe Germany Berlin",
                "Europe Bulgaria Plovdiv",
                "Asia Japan Tokyo",
                "Asia Japan Osaka",
                "NorthAmerica USA NewYork",
                "NorthAmerica USA Boston"
            };

            // -------------------------------------------------
            // Data structure:
            // Continent -> Country -> List of Cities
            // -------------------------------------------------
            Dictionary<string, Dictionary<string, List<string>>> info =
                new Dictionary<string, Dictionary<string, List<string>>>();

            // -------------------------------------------------
            // BUILD DATA STRUCTURE
            // -------------------------------------------------
            foreach (var entry in inputData)
            {
                string[] parts = entry.Split(" ", StringSplitOptions.RemoveEmptyEntries);

                string continent = parts[0];
                string country = parts[1];
                string city = parts[2];

                // If continent exists
                if (info.ContainsKey(continent))
                {
                    // If country exists inside continent
                    if (info[continent].ContainsKey(country))
                    {
                        info[continent][country].Add(city);
                    }
                    else
                    {
                        // Add new country
                        info[continent].Add(country, new List<string> { city });
                    }
                }
                else
                {
                    // Create new continent with first country and city
                    info.Add(
                        continent,
                        new Dictionary<string, List<string>>
                        {
                            { country, new List<string> { city } }
                        }
                    );
                }
            }

            // -------------------------------------------------
            // PRINT RESULT
            // -------------------------------------------------
            foreach (var continent in info)
            {
                Console.WriteLine($"{continent.Key}:");

                foreach (var country in continent.Value)
                {
                    Console.WriteLine($"{country.Key} -> {string.Join(", ", country.Value)}");
                }
            }
        }
    }
}