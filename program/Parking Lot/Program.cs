using System;
using System.Collections.Generic;
using System.Linq;

namespace Parking_Lot
{
    class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------------------------
            // DUMMY INPUT DATA (instead of Console.ReadLine)
            // Format: "IN, plate" or "OUT, plate"
            // -------------------------------------------------
            string[] commands =
            {
                "IN, CA1234AA",
                "IN, CA5678BB",
                "OUT, CA1234AA",
                "IN, CA9999CC",
                "IN, CA5678BB",
                "OUT, CA0000XX"
            };

            // HashSet ensures:
            // - No duplicate license plates
            // - Fast add/remove operations
            HashSet<string> licencePlates = new HashSet<string>();

            // -------------------------------------------------
            // PROCESS COMMANDS
            // -------------------------------------------------
            foreach (var command in commands)
            {
                string[] operations = command.Split(", ", StringSplitOptions.RemoveEmptyEntries);

                string direction = operations[0];
                string plate = operations[1];

                if (direction == "IN")
                {
                    licencePlates.Add(plate);   // car enters
                }
                else if (direction == "OUT")
                {
                    licencePlates.Remove(plate); // car leaves
                }
            }

            // -------------------------------------------------
            // OUTPUT RESULT
            // -------------------------------------------------
            if (licencePlates.Any())
            {
                Console.WriteLine(string.Join(Environment.NewLine, licencePlates));
            }
            else
            {
                Console.WriteLine("Parking Lot is Empty");
            }
        }
    }
}