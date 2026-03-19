using System;
using System.Collections.Generic;

namespace OLMS_Entities.Models;

public partial class Submission
{
    public int SubmissionId { get; set; }

    public int? AssignmentId { get; set; }

    public int? StudentId { get; set; }

    public string? FileUrl { get; set; }

    public DateTime? SubmittedDate { get; set; }

    public double? Grade { get; set; }

    public string? InstructorFeedback { get; set; }

    public virtual Assignment? Assignment { get; set; }

    public virtual Student? Student { get; set; }
}
