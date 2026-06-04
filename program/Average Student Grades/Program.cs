using System;
using System.Collections.Generic;
using System.Linq;

namespace Average_Student_Grades
{
    class Program
    {
        static void Main(string[] args)
        {
            // -------------------------------------------------
            // DUMMY INPUT DATA (instead of Console.ReadLine)
            // Format: "Name Grade"
            // -------------------------------------------------
            string[] inputData =
            {
                "Peter 5.50",
                "George 4.20",
                "Peter 6.00",
                "Maria 5.00",
                "George 5.50"
            };

            // Dictionary:
            // Key   = student name
            // Value = list of all grades for that student
            Dictionary<string, List<decimal>> students =
                new Dictionary<string, List<decimal>>();

            // -------------------------------------------------
            // PROCESS INPUT DATA
            // -------------------------------------------------
            foreach (var entry in inputData)
            {
                string[] parts = entry.Split(" ", StringSplitOptions.RemoveEmptyEntries);

                string name = parts[0];
                decimal grade = decimal.Parse(parts[1]);

                // If student already exists → add grade
                if (students.ContainsKey(name))
                {
                    students[name].Add(grade);
                }
                else
                {
                    // First grade for this student
                    students[name] = new List<decimal> { grade };
                }
            }

            // -------------------------------------------------
            // OUTPUT RESULTS
            // -------------------------------------------------
            foreach (var student in students)
            {
                Console.WriteLine(
                    $"{student.Key} -> " +
                    $"{string.Join(" ", student.Value.Select(g => $"{g:F2}"))} " +
                    $"(avg: {student.Value.Average():F2})"
                );
            }
        }
    }
}