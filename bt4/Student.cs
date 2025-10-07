using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Student
{
    [Key]
    [Required]
    [StringLength(10)]
    public string StudentID { get; set; }

    [Required]
    public string FullName { get; set; }

    public double AverageScore { get; set; }

    [ForeignKey("Faculty")]
    public string FacultyID { get; set; }

    public virtual Faculty Faculty { get; set; }
}