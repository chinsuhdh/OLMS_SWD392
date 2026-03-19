using System;
using System.Collections.Generic;

namespace OLMS_Entities.Models;

public partial class Notification
{
    public int NotiId { get; set; }

    public int? UserId { get; set; }

    public string? Title { get; set; }

    public string? Message { get; set; }

    public bool? IsRead { get; set; }

    public DateTime? SentDate { get; set; }

    public virtual User? User { get; set; }
}