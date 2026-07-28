using ConsoleApp2;
using Microsoft.EntityFrameworkCore;

namespace Lab19
{
    public class StudentPortalContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=LAPTOP-F8DJKTFM;Database=ITI_StudentPortalDB_EF;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed initial 4 Students into the database
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, FullName = "Yara Adel", YearOfStudy = 2, GPA = 3.5, CreditsCompleted = 0 },
                new Student { Id = 2, FullName = "Omar Hesham", YearOfStudy = 3, GPA = 2.8, CreditsCompleted = 0 },
                new Student { Id = 3, FullName = "Nada Samir", YearOfStudy = 1, GPA = 3.9, CreditsCompleted = 0 },
                new Student { Id = 4, FullName = "Kareem Fouad", YearOfStudy = 4, GPA = 3.2, CreditsCompleted = 0 }
            );
        }
    }
}