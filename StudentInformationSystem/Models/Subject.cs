using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentInformationSystem.Models;

public class Subject
{
    public int SubjectId { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Subject Code")]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    [Display(Name = "Subject Name")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 10)]
    public int CreditHours { get; set; }

    [Display(Name = "Instructor")]
    public int InstructorId { get; set; }

    [ForeignKey(nameof(InstructorId))]
    public Instructor? Instructor { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
