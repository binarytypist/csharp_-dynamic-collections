using System;
using System.Collections.Generic;

namespace Unique_Usernames
{
    class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------------------------
            // DUMMY INPUT DATA
            // Simulates usernames entered by users
            // -------------------------------------------------
            string[] inputNames =
            {
                "alice",
                "bob",
                "alice",
                "john",
                "maria",
                "bob",
                "david"
            };

            // -------------------------------------------------
            // HashSet = stores ONLY unique values
            // -------------------------------------------------
            HashSet<string> uniqueUsers = new HashSet<string>();

            // -------------------------------------------------
            // ADD USERS (duplicates automatically ignored)
            // -------------------------------------------------
            foreach (var name in inputNames)
            {
                uniqueUsers.Add(name);
            }

            // -------------------------------------------------
            // OUTPUT RESULT
            // -------------------------------------------------
            Console.WriteLine("Unique usernames:");

            foreach (var user in uniqueUsers)
            {
                Console.WriteLine(user);
            }
        }
    }
}