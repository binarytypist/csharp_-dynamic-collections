using System;
using System.Collections.Generic;
using System.Linq;

namespace SoftUni_Party
{
    class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------------------------
            // DUMMY DATA (instead of Console.ReadLine)
            // First part = invited guests
            // Second part = guests who actually came
            // -------------------------------------------------
            string[] invitedGuests =
            {
                "1A123456", // VIP (starts with digit)
                "2B234567",
                "John1234", // regular guest
                "3C345678"
            };

            string[] arrivedGuests =
            {
                "2B234567",
                "John1234"
            };

            // -------------------------------------------------
            // Two sets:
            // VIP guests (start with digit)
            // Regular guests
            // -------------------------------------------------
            HashSet<string> vipGuests = new HashSet<string>();
            HashSet<string> peasantGuests = new HashSet<string>();

            // -------------------------------------------------
            // CLASSIFY INVITED GUESTS
            // VIP = starts with digit
            // -------------------------------------------------
            foreach (var guest in invitedGuests)
            {
                bool isVip = char.IsDigit(guest[0]);

                if (isVip)
                {
                    vipGuests.Add(guest);
                }
                else
                {
                    peasantGuests.Add(guest);
                }
            }

            // -------------------------------------------------
            // REMOVE GUESTS WHO ARRIVED
            // -------------------------------------------------
            foreach (var guest in arrivedGuests)
            {
                if (vipGuests.Contains(guest))
                {
                    vipGuests.Remove(guest);
                }
                else if (peasantGuests.Contains(guest))
                {
                    peasantGuests.Remove(guest);
                }
            }

            // -------------------------------------------------
            // OUTPUT RESULT
            // -------------------------------------------------
            int totalMissing = vipGuests.Count + peasantGuests.Count;
            Console.WriteLine(totalMissing);

            // VIP first (important guests)
            foreach (var vip in vipGuests)
            {
                Console.WriteLine(vip);
            }

            // Then regular guests
            foreach (var guest in peasantGuests)
            {
                Console.WriteLine(guest);
            }
        }
    }
}