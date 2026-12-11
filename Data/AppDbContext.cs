using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Models;

namespace StudentMvcLab.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // one department can have many courses
        modelBuilder.Entity<Course>()
            .HasOne(c => c.Department)
            .WithMany(d => d.Courses)
            .HasForeignKey(c => c.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // one student can have many enrollments
        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Student)
            .WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Course)
            .WithMany(c => c.Enrollments)
            .HasForeignKey(e => e.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        // the same student cannot enroll twice in the same course
        modelBuilder.Entity<Enrollment>()
            .HasIndex(e => new { e.StudentId, e.CourseId })
            .IsUnique();

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // sample departments
        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, Name = "College of Computer Studies" },
            new Department { Id = 2, Name = "College of Engineering" },
            new Department { Id = 3, Name = "College of Business Administration" }
        );

        // sample courses
        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Title = "ADET - Application Development and Emerging Technologies", Credits = 3, DepartmentId = 1 },
            new Course { Id = 2, Title = "OOP - Object-Oriented Programming", Credits = 3, DepartmentId = 1 },
            new Course { Id = 3, Title = "DSA - Data Structures and Algorithms", Credits = 4, DepartmentId = 1 },
            new Course { Id = 4, Title = "CIRCUITS1 - Circuits 1", Credits = 3, DepartmentId = 2 },
            new Course { Id = 5, Title = "THERMO - Thermodynamics", Credits = 3, DepartmentId = 2 },
            new Course { Id = 6, Title = "ACCTG1 - Financial Accounting 1", Credits = 3, DepartmentId = 3 }
        );

        // sample students
        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, Name = "Serote, Jared Ethan V.", Age = 20, Course = "BSCS" },
            new Student { Id = 2, Name = "Santos, Maria Clara D.", Age = 19, Course = "BSCS" },
            new Student { Id = 3, Name = "Bonifacio, Andres B.", Age = 21, Course = "BSIT" },
            new Student { Id = 4, Name = "Rizal, Jose P.", Age = 22, Course = "BSCE" },
            new Student { Id = 5, Name = "Soberano, Liza A.", Age = 20, Course = "BSBA" }
        );

        // sample enrollments
        modelBuilder.Entity<Enrollment>().HasData(
            new Enrollment { Id = 1, StudentId = 1, CourseId = 1 },
            new Enrollment { Id = 2, StudentId = 1, CourseId = 2 },
            new Enrollment { Id = 3, StudentId = 1, CourseId = 3 },
            new Enrollment { Id = 4, StudentId = 2, CourseId = 1 },
            new Enrollment { Id = 5, StudentId = 2, CourseId = 2 },
            new Enrollment { Id = 6, StudentId = 3, CourseId = 1 },
            new Enrollment { Id = 7, StudentId = 3, CourseId = 3 },
            new Enrollment { Id = 8, StudentId = 4, CourseId = 4 },
            new Enrollment { Id = 9, StudentId = 4, CourseId = 5 },
            new Enrollment { Id = 10, StudentId = 5, CourseId = 6 }
        );
    }
}
