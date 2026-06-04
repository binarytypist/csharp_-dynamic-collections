using System;
using System.Collections.Generic;
using System.Linq;

namespace The_V_Logger
{
    class Program
    {
        // -------------------------------------------------
        // MODEL: Stores follower/following data for each vlogger
        // -------------------------------------------------
        public class Statistics
        {
            public SortedSet<string> Following { get; set; }
            public SortedSet<string> Followers { get; set; }

            public Statistics()
            {
                Following = new SortedSet<string>();
                Followers = new SortedSet<string>();
            }
        }

        static void Main(string[] args)
        {
            // -------------------------------------------------
            // DUMMY INPUT DATA (simulating commands)
            // -------------------------------------------------
            string[] commands =
            {
                "Alice joined",
                "Bob joined",
                "Charlie joined",

                "Alice followed Bob",
                "Charlie followed Bob",
                "Bob followed Alice",
                "Charlie followed Alice"
            };

            // -------------------------------------------------
            // REGISTER OF ALL VLOGGERS
            // -------------------------------------------------
            Dictionary<string, Statistics> register =
                new Dictionary<string, Statistics>();

            // -------------------------------------------------
            // PROCESS COMMANDS
            // -------------------------------------------------
            foreach (var command in commands)
            {
                string[] operations = command.Split(" ", StringSplitOptions.RemoveEmptyEntries);
                string vlogger = operations[0];

                // JOINED
                if (operations[1] == "joined")
                {
                    if (!register.ContainsKey(vlogger))
                    {
                        register[vlogger] = new Statistics();
                    }
                }
                // FOLLOWED
                else if (operations[1] == "followed")
                {
                    string secondVl = operations[2];

                    // validation rules:
                    // - both must exist
                    // - cannot follow yourself
                    if (register.ContainsKey(vlogger) &&
                        register.ContainsKey(secondVl) &&
                        vlogger != secondVl)
                    {
                        // prevent duplicate follow
                        if (!register[vlogger].Following.Contains(secondVl))
                        {
                            register[vlogger].Following.Add(secondVl);
                            register[secondVl].Followers.Add(vlogger);
                        }
                    }
                }
            }

            // -------------------------------------------------
            // OUTPUT SUMMARY
            // -------------------------------------------------
            Console.WriteLine($"The V-Logger has a total of {register.Count} vloggers in its logs.");

            int place = 1;

            foreach (var item in register
                .OrderByDescending(x => x.Value.Followers.Count)
                .ThenBy(x => x.Value.Following.Count))
            {
                Console.WriteLine($"{place}. {item.Key} : {item.Value.Followers.Count} followers, {item.Value.Following.Count} following");

                // Show followers only for top 1
                if (place == 1)
                {
                    foreach (var follower in item.Value.Followers)
                    {
                        Console.WriteLine($"*  {follower}");
                    }
                }

                place++;
            }
        }
    }
}