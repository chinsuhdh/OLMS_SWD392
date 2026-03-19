using System;
using System.Collections.Generic;

namespace OLMS_Entities.Models;

public partial class Instructor
{
    public int InstructorId { get; set; }

    public int UserId { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    public virtual User User { get; set; } = null!;
}
