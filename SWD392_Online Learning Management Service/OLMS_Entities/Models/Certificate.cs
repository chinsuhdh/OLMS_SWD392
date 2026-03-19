using System;
using System.Collections.Generic;

namespace OLMS_Entities.Models;

public partial class Certificate
{
    public int CertificateId { get; set; }

    public int? StudentId { get; set; }

    public int? CourseId { get; set; }

    public DateTime? IssueDate { get; set; }

    public string? CertificateUrl { get; set; }

    public virtual Course? Course { get; set; }

    public virtual Student? Student { get; set; }
}