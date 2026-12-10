using System.ComponentModel.DataAnnotations;

namespace StudentMvcLab.Models;

public class Course
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Course Title")]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Range(1, 12)]
    public int Credits { get; set; }

    [Display(Name = "Department")]
    public int DepartmentId { get; set; }

    public Department? Department { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
