// Lab ID: 19
// Student Name: Malak Mostafa Mohamed

using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp2
{
    public interface IPrintable
    {
        void PrintDetails();
    }

    public abstract class Person
    {
        public string FullName { get; set; }
        public Person(string fullName) { FullName = fullName; }
        public virtual void PrintBasicInfo() => Console.Write($"Person: {FullName}");
        public abstract string GetRoleDescription();
    }

    public class Student : Person, IPrintable
    {
        public int Id { get; set; }
        public double GPA { get; set; }
        public int YearOfStudy { get; set; }
        public int CreditsCompleted { get; set; }

        public Student() : base("") { }

        public Student(string fullName, int yearOfStudy, double gpa) : base(fullName)
        {
            YearOfStudy = yearOfStudy;
            GPA = gpa;
        }

        public override string GetRoleDescription() => "Student";

        public void PrintDetails() => Console.WriteLine($"[Student Record] {FullName} | Academic Year: {YearOfStudy} | Cumulative GPA: {GPA:F2}");
    }

    public class Instructor : Person, IPrintable
    {
        public int YearsOfExperience { get; set; }
        public string AssignedCourseName { get; set; }

        public Instructor(string fullName, int yearsOfExperience, string assignedCourseName = "") : base(fullName)
        {
            YearsOfExperience = yearsOfExperience;
            AssignedCourseName = assignedCourseName;
        }

        public override string GetRoleDescription() => "Instructor";
        public void PrintDetails() => Console.WriteLine($"[Instructor Record] {FullName} | Teaching Exp: {YearsOfExperience} yrs");
    }

    public class Course : IPrintable
    {
        public int Id { get; set; }
        public string CourseName { get; set; }
        public int Credits { get; set; }

        public Course() { }

        public Course(string courseName, int credits)
        {
            CourseName = courseName;
            Credits = credits;
        }

        public void PrintDetails() => Console.WriteLine($"[Course Overview] {CourseName} ({Credits} Credit Hours)");
    }

    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class Tracker<T>
    {
        private List<T> _items = new List<T>();
        // Capacity Calculation based on Lab ID 19: (19 % 3) + 2 = 3
        private const int MaxCapacity = 3;

        public void Add(T item)
        {
            if (_items.Count >= MaxCapacity)
            {
                Console.WriteLine($"[Tracker Overflow Warning] Max limit ({MaxCapacity}) reached! Unable to store more items.");
                return;
            }
            _items.Add(item);
            Console.WriteLine($"Successfully registered entry in Tracker. Total elements now: {_items.Count}");
        }

        public List<T> GetAll() => _items;
    }

    public static class CustomLinqExtensions
    {
        public static IEnumerable<Student> MyTopStudents(this IEnumerable<Student> source)
        {
            return source.Where(s => s.GPA >= 3.4);
        }
    }

    internal class Program
    {
        static List<Student> FilterStudents(List<Student> list, Func<Student, bool> predicate)
        {
            List<Student> result = new List<Student>();
            foreach (var student in list)
            {
                if (predicate(student))
                    result.Add(student);
            }
            return result;
        }

        static bool IsAboveMyThreshold(Student s) => s.GPA > 3.6;

        static void ApplyToAll(List<Student> students, Action<Student> action)
        {
            foreach (var student in students)
            {
                action(student);
            }
        }

        static T FindFirst<T>(List<T> list, Func<T, bool> predicate) where T : class
        {
            foreach (var item in list)
            {
                if (predicate(item))
                    return item;
            }
            return null;
        }

        static void PrintAllNames<T>(List<T> items) where T : Person
        {
            foreach (T item in items)
            {
                Console.WriteLine(item.FullName);
            }
        }

        static void Main(string[] args)
        {
            // Seed Data initialization for InMemory collection
            List<Student> students = new List<Student>
            {
                new Student("Yara Adel", 2, 3.5),
                new Student("Omar Hesham", 3, 2.8),
                new Student("Nada Samir", 1, 3.9),
                new Student("Kareem Fouad", 4, 3.2)
            };

            List<Instructor> instructors = new List<Instructor>
            {
                new Instructor("Hamdy", 10, "Web Development Using .NET"),
                new Instructor("Mona Khalil", 6, "Database Fundamentals")
            };

            List<Course> courses = new List<Course>
            {
                new Course("Web Development Using .NET", 4),
                new Course("Database Fundamentals", 3)
            };

            Console.WriteLine("--- PART C: Eliminating Code Redundancy ---");

            List<Student> filteredNamed = FilterStudents(students, IsAboveMyThreshold);
            Console.WriteLine($"Matching students via Named Method (GPA > 3.6): {filteredNamed.Count} found");

            List<Student> filteredLambda = FilterStudents(students, s => s.GPA > 3.6);
            Console.WriteLine($"Matching students via Anonymous Lambda (GPA > 3.6): {filteredLambda.Count} found");

            Console.WriteLine("\n--- Processing List via ApplyToAll ---");
            ApplyToAll(students, s => Console.WriteLine($"--> Member Name: {s.FullName} | GPA Score: {s.GPA:F2}"));

            Console.WriteLine("\n--- PART D: Custom Generic Implementation ---");

            var firstStudent = FindFirst(students, s => s.GPA > 3.8);
            Console.WriteLine($"First Student matching criteria (GPA > 3.8): {(firstStudent != null ? firstStudent.FullName : "None Found")}");

            var firstInstructor = FindFirst(instructors, i => i.YearsOfExperience >= 10);
            Console.WriteLine($"First Instructor matching criteria (Exp >= 10): {(firstInstructor != null ? firstInstructor.FullName : "None Found")}");

            var firstCourse = FindFirst(courses, c => c.Credits == 4);
            Console.WriteLine($"First Course matching criteria (4 Credits): {(firstCourse != null ? firstCourse.CourseName : "None Found")}");

            Console.WriteLine("\n--- Testing Tracker<T> Capacity (Maximum Limit: 3) ---");
            Tracker<Student> studentTracker = new Tracker<Student>();
            studentTracker.Add(students[0]);
            studentTracker.Add(students[1]);
            studentTracker.Add(students[2]);
            studentTracker.Add(students[3]);

            Tracker<Course> courseTracker = new Tracker<Course>();
            courseTracker.Add(courses[0]);

            Console.WriteLine("\n--- Outputting Names via PrintAllNames ---");
            PrintAllNames(students);

            Console.WriteLine("\n--- PART E: Practical LINQ Expressions ---");

            var q1 = students.Where(s => s.YearOfStudy == 4).Select(s => s.FullName).ToList();
            Console.WriteLine($"E1 (Method Syntax - Level 4 Students): {string.Join(", ", q1)}");

            var q2 = students.OrderByDescending(s => s.GPA).Select(s => $"{s.FullName} -> GPA: {s.GPA:F2}");
            Console.WriteLine("\nE2 (Sorted by GPA Highest to Lowest):");
            foreach (var item in q2) Console.WriteLine(item);

            var q3 = students.Where(s => s.GPA > 3.6).OrderBy(s => s.FullName).Select(s => s.FullName);
            Console.WriteLine("\nE3 (Chained Method Syntax - High Achievers [A-Z]):");
            foreach (var name in q3) Console.WriteLine(name);

            var q4 = from s in students
                     where s.GPA > 3.0
                     orderby s.FullName
                     select s.FullName;
            Console.WriteLine("\nE4 (SQL Query Syntax - GPA > 3.0 Alphabetical):");
            foreach (var name in q4) Console.WriteLine(name);

            var q5 = from s in students
                     where s.YearOfStudy <= 2
                     select $"{s.FullName} | Enrolled Year: {s.YearOfStudy}";
            Console.WriteLine("\nE5 (SQL Query Syntax - Junior Level Students):");
            foreach (var str in q5) Console.WriteLine(str);

            Console.WriteLine("\n--- Part B2 Output ---");
            foreach (var g in students.GroupBy(s => s.YearOfStudy))
            {
                Console.Write($"{g.Key} ");
            }
            Console.WriteLine();

            Console.WriteLine("\n--- PART C: Aggregates and Grouping ---");

            #region C1. Seven Aggregates
            Console.WriteLine("\n--- C1: Seven Aggregates ---");

            int totalCount = students.Count();
            int countAboveThreshold = students.Count(s => s.GPA > 3.4);
            double avgGpa = Math.Round(students.Average(s => s.GPA), 2);
            double highestGpa = students.Max(s => s.GPA);
            double lowestGpa = students.Min(s => s.GPA);
            bool anyBelowTwo = students.Any(s => s.GPA < 2.0);
            bool allAboveTwo = students.All(s => s.GPA >= 2.0);

            Console.WriteLine($"1. Total Count: {totalCount}");
            Console.WriteLine($"2. Count above Threshold (3.4): {countAboveThreshold}");
            Console.WriteLine($"3. Average GPA: {avgGpa:F2}");
            Console.WriteLine($"4. Highest GPA: {highestGpa}");
            Console.WriteLine($"5. Lowest GPA: {lowestGpa}");
            Console.WriteLine($"6. Any student below 2.0? {anyBelowTwo}");
            Console.WriteLine($"7. All students >= 2.0? {allAboveTwo}");
            #endregion

            #region C2 & C3. Empty-collection exception & Guard Fix
            Console.WriteLine("\n--- C2 & C3: Empty Collection Test & Guard ---");

            List<Student> emptyStudents = new List<Student>();

            Console.WriteLine($"Safe Count on empty list: {emptyStudents.Count()}");
            Console.WriteLine($"Safe Any on empty list: {emptyStudents.Any()}");

            if (emptyStudents.Any())
            {
                double safeAvg = emptyStudents.Average(s => s.GPA);
                Console.WriteLine($"Average GPA: {safeAvg}");
            }
            else
            {
                Console.WriteLine("Guard Action: Collection is empty, average calculation skipped.");
            }
            #endregion

            #region C4. Grouping by YearOfStudy
            Console.WriteLine("\n--- C4: Grouping by YearOfStudy ---");

            var groupedByYear = students.GroupBy(s => s.YearOfStudy);

            foreach (var group in groupedByYear)
            {
                Console.WriteLine($"Academic Year Key: {group.Key} | Count: {group.Count()}");
                foreach (var st in group)
                {
                    Console.WriteLine($"   - {st.FullName} (GPA: {st.GPA})");
                }
            }
            #endregion

            #region C5. Grouping by Computed Key (Threshold = 3.4)
            Console.WriteLine("\n--- C5: Grouping by Computed Key (Threshold = 3.4) ---");

            var groupedByThreshold = students.GroupBy(s => s.GPA >= 3.4 ? "High Honors (GPA >= 3.4)" : "Regular Status (GPA < 3.4)");

            foreach (var group in groupedByThreshold)
            {
                Console.WriteLine($"\nBucket: {group.Key} | Count: {group.Count()}");
                foreach (var st in group)
                {
                    Console.WriteLine($"   - {st.FullName} (GPA: {st.GPA})");
                }
            }
            #endregion

            #region C6. Sorted Grouping
            Console.WriteLine("\n--- C6: Grouping by YearOfStudy (Sorted by Key) ---");

            var sortedGroupedByYear = students.GroupBy(s => s.YearOfStudy)
                                              .OrderBy(g => g.Key);

            foreach (var group in sortedGroupedByYear)
            {
                Console.WriteLine($"Academic Year Key: {group.Key} | Count: {group.Count()}");
                foreach (var st in group)
                {
                    Console.WriteLine($"   - {st.FullName} (GPA: {st.GPA})");
                }
            }
            #endregion

            Console.WriteLine("\n--- PART D: Join and Its Silent Failure ---");

            #region D1. Join in Method Syntax
            Console.WriteLine("\n--- D1: Method Syntax Join ---");
            var methodJoin = instructors.Join(
                courses,
                inst => inst.AssignedCourseName,
                crs => crs.CourseName,
                (inst, crs) => new { InstructorName = inst.FullName, CourseName = crs.CourseName, Credits = crs.Credits }
            );

            foreach (var item in methodJoin)
            {
                Console.WriteLine($"Instructor: {item.InstructorName} | Course: {item.CourseName} | Credits: {item.Credits}");
            }
            #endregion

            #region D2. Join in Query Syntax
            Console.WriteLine("\n--- D2: Query Syntax Join ---");
            var queryJoin = from inst in instructors
                            join crs in courses
                            on inst.AssignedCourseName equals crs.CourseName
                            select new { InstructorName = inst.FullName, CourseName = crs.CourseName, Credits = crs.Credits };

            foreach (var item in queryJoin)
            {
                Console.WriteLine($"Instructor: {item.InstructorName} | Course: {item.CourseName} | Credits: {item.Credits}");
            }
            #endregion

            #region D3 & D4. Add Myself & Re-run Join
            Console.WriteLine("\n--- D3 & D4: Adding Myself & Re-running Join ---");

            instructors.Add(new Instructor("Malak Mostafa Mohamed", 7, "Machine Learning"));

            var newJoin = instructors.Join(
                courses,
                inst => inst.AssignedCourseName,
                crs => crs.CourseName,
                (inst, crs) => new { InstructorName = inst.FullName, CourseName = crs.CourseName, Credits = crs.Credits }
            ).ToList();

            Console.WriteLine($"Instructors IN: {instructors.Count}");
            Console.WriteLine($"Rows OUT: {newJoin.Count}");
            #endregion

            Console.WriteLine("\n--- PART E: Deferred Execution & Own Operator ---");

            #region E1 & E2. Prove Deferred Execution
            Console.WriteLine("\n--- E1 & E2: Deferred Execution Proof ---");

            var deferredQuery = students.Where(s => s.GPA > 3.0);
            students.Add(new Student("Layla Mostafa", 2, 3.7));

            int countResult = deferredQuery.Count();
            Console.WriteLine($"Count of students with GPA > 3.0: {countResult}");

            students.RemoveAll(s => s.FullName == "Layla Mostafa");
            #endregion

            #region E3. Reproduce Multiple Enumeration Bug
            Console.WriteLine("\n--- E3: Reproducing Multiple Enumeration Bug ---");

            var unbufferedQuery = students.Where(s => s.GPA > 3.0);

            int c1 = unbufferedQuery.Count();
            foreach (var st in unbufferedQuery) { }
            double c3 = unbufferedQuery.Average(s => s.GPA);
            #endregion

            #region E4. Fix Multiple Enumeration Bug
            Console.WriteLine("\n--- E4: Fixing Multiple Enumeration Bug ---");

            var bufferedQuery = students.Where(s => s.GPA > 3.0).ToList();

            int fixedCount = bufferedQuery.Count();
            foreach (var st in bufferedQuery) { }
            double fixedAvg = bufferedQuery.Average(s => s.GPA);

            Console.WriteLine($"Buffered Count: {fixedCount} | Buffered Avg: {fixedAvg:F2}");
            #endregion

            #region E5. Custom Extension Method Test
            Console.WriteLine("\n--- E5: MyTopStudents Extension Method Test ---");

            var topStudentNames = students.MyTopStudents()
                                          .OrderBy(s => s.FullName)
                                          .Select(s => s.FullName)
                                          .ToList();

            Console.WriteLine("Top Students (A-Z):");
            foreach (var name in topStudentNames)
            {
                Console.WriteLine($" - {name}");
            }
            #endregion

            /*
               ------------------------------------------------------------------------
               PART G: Migration Analysis (AddCreditsCompleted)
               ------------------------------------------------------------------------

               1. Up() Method Operation:
                  - Up() performs an 'AddColumn' operation on the Students table (not CreateTable).

               2. Why this difference matters for existing rows:
                  - AddColumn alters the existing table structure without dropping it.
                  - This ensures that all existing student records in the database are preserved without data loss.

               3. Row count in SSMS after Update-Database:
                  - Total rows in Students table: 4 students.
                  - The new column 'CreditsCompleted' is populated with default value (0) for all existing rows.
               ------------------------------------------------------------------------
            */

            Console.WriteLine("\n--- PART H: Query the Database with LINQ ---");

            using (var context = new Lab19.StudentPortalContext())
            {
                // Part H1: Guard Clause to ensure DB is populated
                if (!context.Students.Any())
                {
                    context.Students.AddRange(
                        new Student { FullName = "Yara Adel", YearOfStudy = 2, GPA = 3.5, CreditsCompleted = 0 },
                        new Student { FullName = "Omar Hesham", YearOfStudy = 3, GPA = 2.8, CreditsCompleted = 0 },
                        new Student { FullName = "Nada Samir", YearOfStudy = 1, GPA = 3.9, CreditsCompleted = 0 },
                        new Student { FullName = "Kareem Fouad", YearOfStudy = 4, GPA = 3.2, CreditsCompleted = 0 }
                    );
                    context.SaveChanges();
                }

                // Part H2: LINQ Chain against DB Context
                var dbQuery = context.Students
                                     .Where(s => s.GPA > 3.0)
                                     .OrderByDescending(s => s.GPA)
                                     .Select(s => s.FullName)
                                     .ToList();

                Console.WriteLine("\nHigh Achievers from SQL Server (GPA > 3.0 OrderByDesc):");
                foreach (var name in dbQuery)
                {
                    Console.WriteLine($" - {name}");
                }

                // Part H3: Aggregates against DB
                double dbAvgGpa = context.Students.Average(s => s.GPA);
                int dbStudentCount = context.Students.Count();

                Console.WriteLine($"\nDB Aggregates -> Total Count: {dbStudentCount} | Average GPA: {dbAvgGpa:F2}");

                /*
                  
                   PART H4: Answer to Difference Question
                   

                   1. context.Students.Where(s => s.GPA > 3.0).ToList()
                      - Type: IQueryable
                      - Behavior: The filtering (.Where) is converted into a SQL query and executed 
                        on the SQL Server database. Only the matching rows are transferred over the network.
                      - Usage: Used this one because it is efficient and optimized for performance.

                   2. context.Students.ToList().Where(s => s.GPA > 3.0)
                      - Type: IEnumerable
                      - Behavior: .ToList() pulls ALL records from the SQL Server database into RAM first, 
                        and then C# performs the filtering locally in memory.
                      - Usage: Inefficient for real databases with large datasets.
                   ------------------------------------------------------------------------
                */
            }
            /*
   PART I — Wrap-Up Reflection
   

   1. Derived Values (Lab ID 19):
      - Capacity: (19 % 3) + 2 = 3
      - Threshold: 3.0 + (19 % 5) * 0.1 = 3.4
      - Seed Count: 3 + (19 % 3) = 4

   2. Part D (Missing Join Row vs Crash):
      - El-Crash bayen w byethal b-so3lah, laken el-Missing Join Row byesqet data men ghair ma yedi error. Dah momken y'a5rab reports w y3mel data loss sa3b tetkeshef.

   3. Part F (Add-Migration vs Update-Database):
      - Dah Safety Feature 3ashan Add-Migration bet3mel review w check lel C# code el-awel, w Update-Database hya el-betnafez 3ala el-DB. Dah byemna3 destructive SQL changes b-el-ghalat.

   4. Part H (Database LINQ & Deferred Execution):
      - El-Fark: El-List btetnafes f-el-RAM b-C# code, laken el-DbContext (IQueryable) betet-translate l-SQL query w beteb3at 3al-network.
      - Deferred Execution ahm hnak 3ashan mabyeb3atsh lel-DB ghair lmma n-call (.ToList), f-EF Core byeb3at query wa7da optimized bedal ma y-load el-Data kullaha w yestahlek Network.
*/
        }
    }
}