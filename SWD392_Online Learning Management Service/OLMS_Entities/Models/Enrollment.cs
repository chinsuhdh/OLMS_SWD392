using System;
using System.Collections.Generic;

namespace OLMS_Entities.Models;

public partial class Enrollment
{
    public int EnrollmentId { get; set; }

    public int? StudentId { get; set; }

    public int? CourseId { get; set; }

    public DateTime? EnrollDate { get; set; }

    public double? Progress { get; set; }

    public double? FinalGrade { get; set; }

    public DateTime? LastAccessDate { get; set; }

    public string? Status { get; set; }

    public virtual Course? Course { get; set; }

    public virtual Student? Student { get; set; }
}
