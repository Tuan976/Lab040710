using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

public class Faculty
{
    [Key]
    public string FacultyID { get; set; }

    public string FacultyName { get; set; }

    public virtual ICollection<Student> Students { get; set; }
}