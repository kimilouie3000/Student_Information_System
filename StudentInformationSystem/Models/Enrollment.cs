using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentInformationSystem.Models;

public class Enrollment
{
    public int EnrollmentId { get; set; }

    [Display(Name = "Student")]
    public int StudentId { get; set; }

    [Display(Name = "Subject")]
    public int SubjectId { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Enrollment Date")]
    public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow.Date;

    [Range(0, 100)]
    public decimal? Grade { get; set; }

    [ForeignKey(nameof(StudentId))]
    public Student? Student { get; set; }

    [ForeignKey(nameof(SubjectId))]
    public Subject? Subject { get; set; }
}
