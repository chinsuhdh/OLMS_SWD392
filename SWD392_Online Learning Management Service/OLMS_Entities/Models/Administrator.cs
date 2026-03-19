using System;
using System.Collections.Generic;

namespace OLMS_Entities.Models;

public partial class Administrator
{
    public int AdminId { get; set; }

    public int UserId { get; set; }

    public string? Department { get; set; }

    public int? AccessLevel { get; set; }

    public virtual User User { get; set; } = null!;
}
