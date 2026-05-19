using System.ComponentModel.DataAnnotations;

namespace CodeFirstStudentApp
{
    public class Student
    {
        // Entity Framework recognizes "Id" or "StudentId" as the Primary Key automatically
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
using System.Data.Entity;

namespace CodeFirstStudentApp
{
    public class SchoolContext : DbContext
    {
        // The name in the constructor will be the name of your database in SQL LocalDB
        public SchoolContext() : base("StudentDatabase") 
        {
        }

        // Each DbSet represents a table in your database
        public DbSet<Student> Students { get; set; }
    }
}
using System;

namespace CodeFirstStudentApp
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var db = new SchoolContext())
            {
                // Create a new Student object
                Console.WriteLine("Creating a new student...");
                var student = new Student { FirstName = "Terry", LastName = "Crews" };

                // Add the student to the context
                db.Students.Add(student);

                // Save changes to the database
                db.SaveChanges();

                Console.WriteLine("Student successfully added to the database!");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }
    }
}
