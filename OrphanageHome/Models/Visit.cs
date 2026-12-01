#nullable disable
using System;
using System.Collections.Generic;

namespace OrphanageHome.Models;

public partial class Visit
{
    public int VisitId { get; set; }

    public int VisitorUserId { get; set; }

    public DateTime VisitDate { get; set; }

    public string Status { get; set; }

    public string Purpose { get; set; }

    public string Notes { get; set; }

    public virtual User VisitorUser { get; set; }
}