using System;
using System.Collections.Generic;

namespace OLMS_Entities.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public int UserId { get; set; }

    public string? StudentCode { get; set; }

    public double? Gpa { get; set; }

    public string? Major { get; set; }

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual ICollection<QuizResult> QuizResults { get; set; } = new List<QuizResult>();

    public virtual ICollection<Submission> Submissions { get; set; } = new List<Submission>();

    public virtual User User { get; set; } = null!;

    public ICollection<Certificate>? Certificates { get; set; }
}
