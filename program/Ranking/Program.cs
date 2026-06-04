using System;
using System.Collections.Generic;
using System.Linq;

namespace Ranking
{
    class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------------------------
            // DUMMY INPUT DATA
            // Contests: language => password
            // -------------------------------------------------
            string[] contestInput =
            {
                "C#-Advanced:pass123",
                "JavaScript:js456",
                "Python:py789"
            };

            // -------------------------------------------------
            // DUMMY SUBMISSIONS DATA
            // language=>password=>user=>points
            // -------------------------------------------------
            string[] submissionInput =
            {
                "C#-Advanced=>pass123=>Alice=>350",
                "JavaScript=>js456=>Alice=>200",
                "Python=>py789=>Bob=>400",
                "C#-Advanced=>pass123=>Bob=>300",
                "Python=>py789=>Alice=>450",
                "JavaScript=>wrong=>Bob=>999" // invalid (wrong password)
            };

            // -------------------------------------------------
            // STORES VALID CONTEST PASSWORDS
            // -------------------------------------------------
            Dictionary<string, string> langWithPass = new Dictionary<string, string>();

            // -------------------------------------------------
            // USER DATABASE
            // user -> (language -> best points)
            // -------------------------------------------------
            Dictionary<string, Dictionary<string, int>> database =
                new Dictionary<string, Dictionary<string, int>>();

            // -------------------------------------------------
            // LOAD CONTESTS
            // -------------------------------------------------
            foreach (var line in contestInput)
            {
                string[] operations = line.Split(":");
                string language = operations[0];
                string pass = operations[1];

                if (!langWithPass.ContainsKey(language))
                {
                    langWithPass.Add(language, pass);
                }
            }

            // -------------------------------------------------
            // PROCESS SUBMISSIONS
            // -------------------------------------------------
            foreach (var line in submissionInput)
            {
                string[] operations = line.Split("=>");

                string language = operations[0];
                string pass = operations[1];
                string user = operations[2];
                int points = int.Parse(operations[3]);

                // validate contest + password
                if (langWithPass.ContainsKey(language) &&
                    langWithPass[language] == pass)
                {
                    if (!database.ContainsKey(user))
                    {
                        database[user] = new Dictionary<string, int>();
                    }

                    // keep best score per contest
                    if (!database[user].ContainsKey(language))
                    {
                        database[user].Add(language, points);
                    }
                    else
                    {
                        database[user][language] =
                            Math.Max(database[user][language], points);
                    }
                }
            }

            // -------------------------------------------------
            // FIND BEST CANDIDATE
            // -------------------------------------------------
            string bestUser = "";
            int bestPoints = 0;

            foreach (var student in database)
            {
                int total = student.Value.Values.Sum();

                if (total > bestPoints)
                {
                    bestPoints = total;
                    bestUser = student.Key;
                }
            }

            Console.WriteLine($"Best candidate is {bestUser} with total {bestPoints} points.");
            Console.WriteLine("Ranking:");

            // -------------------------------------------------
            // OUTPUT RANKING
            // -------------------------------------------------
            foreach (var user in database.OrderBy(x => x.Key))
            {
                Console.WriteLine(user.Key);

                foreach (var contest in user.Value.OrderByDescending(x => x.Value))
                {
                    Console.WriteLine($"#  {contest.Key} -> {contest.Value}");
                }
            }
        }
    }
}