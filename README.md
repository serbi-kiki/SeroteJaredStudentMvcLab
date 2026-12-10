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

## Final Activity #3 Features

### 1. Course search and department filter (server-side)

`CoursesController.Index(string? searchString, int? departmentId)` filters the
`IQueryable` *before* it is materialised, so filtering happens in SQL rather
than in memory. The Razor view exposes a Bootstrap filter card with a title
search box, a department drop-down populated through `ViewBag.Departments`,
and Filter/Reset buttons. The active search term and department stay selected
after the postback.

### 2. Student details with enrolled subjects

`StudentsController.Details(int id)` uses multi-level eager loading:

```csharp
_context.Students
    .Include(s => s.Enrollments)
        .ThenInclude(e => e.Course)
            .ThenInclude(c => c!.Department)
```

`Views/Students/Details.cshtml` renders the student profile card plus a table
of enrolled courses (enrollment ID, course title, department), with a warning
alert for students who have no enrollments. A **Details** button was added to
the Students list.

### 3. Relational delete protection

`DepartmentsController.DeleteConfirmed` loads the department together with its
courses; when courses exist it adds a model error and returns the Delete view
instead of removing the row. `Views/Departments/Delete.cshtml` renders that
message through `<div asp-validation-summary="ModelOnly" class="alert alert-danger"></div>`.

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
