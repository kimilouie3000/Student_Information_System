using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentInformationSystem.Models;

public class Course
{
    public int CourseId { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Course Code")]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    [Display(Name = "Course Name")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 10)]
    public int Credits { get; set; }

    [Display(Name = "Department")]
    public int DepartmentId { get; set; }

    [ForeignKey(nameof(DepartmentId))]
    public Department? Department { get; set; }

    public ICollection<Student> Students { get; set; } = new List<Student>();
}
