# SeroteJaredStudentMvcLab

ASP.NET Core MVC + Entity Framework Core (SQLite) laboratory project for
**COMP 003 / StudentMvcLab**. The application manages four related entities —
Departments, Courses, Students, and Enrollments — with full CRUD screens built
on Razor views and Bootstrap 5.

## Tech Stack

| Component | Version |
|-----------|---------|
| .NET SDK | 10.0 |
| ASP.NET Core MVC | 10.0 |
| EF Core + EF Core SQLite | 10.0 |
| Database | SQLite (`StudentMvcLab.db`) |
| UI | Bootstrap 5, Razor views |

## Data Model

```
Department 1 ──── * Course
Course     1 ──── * Enrollment * ──── 1 Student
```

* A `Department` owns many `Course` records.
* A `Student` enrolls in many `Course` records through `Enrollment`.
* Foreign keys use `DeleteBehavior.Restrict`, so parent rows cannot be deleted
  while dependent rows still reference them.
* `(StudentId, CourseId)` is unique, preventing duplicate enrollments.

## Getting Started

```bash
# 1. Restore packages
dotnet restore

# 2. Create the SQLite database from the committed migrations
dotnet ef database update

# 3. Run the application
dotnet run
```

The default connection string lives in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=StudentMvcLab.db"
}
```

`Program.cs` also calls `db.Database.Migrate()` at startup, so a missing
database is created automatically from the `Migrations/` folder.

## Seeded Sample Data

| Entity | Rows |
|--------|------|
| Departments | 3 |
| Courses | 6 |
| Students | 5 |
| Enrollments | 10 |

## Project Structure

```
Controllers/   DepartmentsController, CoursesController,
               StudentsController, EnrollmentsController, HomeController
Data/          AppDbContext (relationships + HasData seeding)
Migrations/    EF Core migrations (committed)
Models/        Department, Course, Student, Enrollment
Views/         Razor views for every controller
wwwroot/       Bootstrap, jQuery, site.css
```

## Git Workflow

* `main` holds the stable, reviewed code.
* `SeroteJared` is the feature branch used for the final activities and is
  merged back into `main` when an activity is complete.
* `bin/`, `obj/`, `.vs/`, and `.vscode/` are excluded through `.gitignore`;
  the `Migrations/` folder is committed.
