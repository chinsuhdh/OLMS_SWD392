using System;
using System.Collections.Generic;

namespace OLMS_Entities.Models;

public partial class Material
{
    public int MaterialId { get; set; }

    public string? FileName { get; set; }

    public string? FileUrl { get; set; }

    public string? FileType { get; set; }

    public int? LessonId { get; set; }

    public virtual Lesson? Lesson { get; set; }
}
