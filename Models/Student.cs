using System.ComponentModel.DataAnnotations;

namespace StudentMvcLab.Models;

public class Student
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Student Name")]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Range(15, 80)]
    public int Age { get; set; }

    [Required]
    [Display(Name = "Program")]
    [StringLength(20)]
    public string Course { get; set; } = string.Empty;

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
