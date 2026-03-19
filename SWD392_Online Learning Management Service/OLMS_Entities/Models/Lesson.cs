using System;
using System.Collections.Generic;

namespace OLMS_Entities.Models;

public partial class Lesson
{
    public int LessonId { get; set; }

    public string Title { get; set; } = null!;

    public string? Content { get; set; }

    public string? VideoUrl { get; set; }

    public int? CourseId { get; set; }

    public virtual Course? Course { get; set; }

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
