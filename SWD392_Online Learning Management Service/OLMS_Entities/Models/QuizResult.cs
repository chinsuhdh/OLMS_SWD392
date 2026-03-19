using System;
using System.Collections.Generic;

namespace OLMS_Entities.Models;

public partial class QuizResult
{
    public int ResultId { get; set; }

    public int? QuizId { get; set; }

    public int? StudentId { get; set; }

    public double? Score { get; set; }

    public DateTime? DateTaken { get; set; }

    public virtual Quiz? Quiz { get; set; }

    public virtual Student? Student { get; set; }
}
