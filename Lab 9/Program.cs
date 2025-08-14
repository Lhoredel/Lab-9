using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_9
{
    class Course
    {
        public string Code { get; }
        public string Name { get; }
        public List<string> Prerequisites { get; }
        public string TimeSlot { get; }

        public Course(string code, string name, List<string> prerequisites, string timeSlot)
        {
            Code = code.ToUpper();
            Name = name;
            Prerequisites = prerequisites.Select(p => p.ToUpper()).ToList();
            TimeSlot = timeSlot;
        }

        public bool CanEnroll(HashSet<string> completedCourses, out List<string> missingPrereqs)
        {
            missingPrereqs = Prerequisites.Where(p => !completedCourses.Contains(p)).ToList();
            return missingPrereqs.Count == 0;
        }

        public bool ConflictsWith(Course other)
        {
            return TimeSlot.Equals(other.TimeSlot, StringComparison.OrdinalIgnoreCase);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            
            var catalog = new List<Course>
            {
                new Course("CS101", "Intro to CS", new List<string>(), "Mon 9-11"),
                new Course("CS102", "Data Structures", new List<string>{"CS101"}, "Mon 11-1"),
                new Course("CS201", "Algorithms", new List<string>{"CS102"}, "Tue 9-11"),
                new Course("MATH101", "Calculus I", new List<string>(), "Mon 9-11"),
            };

            
            var completed = new HashSet<string>(new[] { "cs101" }.Select(c => c.ToUpper()));

            
            var requestedCodes = new[] { "cs102", "cs201", "math101" }.Select(c => c.ToUpper()).ToList();

            var approved = new List<Course>();
            var rejectionReasons = new Dictionary<string, List<string>>();

            foreach (var code in requestedCodes)
            {
                var course = catalog.FirstOrDefault(c => c.Code == code);
                if (course == null)
                {
                    rejectionReasons[code] = new List<string> { "Course not found in catalog." };
                    continue;
                }

              
                if (!course.CanEnroll(completed, out var missing))
                {
                    rejectionReasons[code] = new List<string> { $"Missing prerequisites: {string.Join(", ", missing)}" };
                    continue;
                }

                
                var conflict = approved.FirstOrDefault(a => a.ConflictsWith(course));
                if (conflict != null)
                {
                    rejectionReasons[code] = new List<string> { $"Schedule conflict with {conflict.Code} ({conflict.TimeSlot})" };
                    continue;
                }

                approved.Add(course);
            }

            
            Console.WriteLine("Approved Courses:");
            foreach (var c in approved)
                Console.WriteLine($"{c.Code}: {c.Name} ({c.TimeSlot})");

            Console.WriteLine("\nRejected Courses:");
            foreach (var code in requestedCodes)
            {
                if (rejectionReasons.ContainsKey(code))
                    Console.WriteLine($"{code}: {string.Join("; ", rejectionReasons[code])}");
            }
        }
    }
}
