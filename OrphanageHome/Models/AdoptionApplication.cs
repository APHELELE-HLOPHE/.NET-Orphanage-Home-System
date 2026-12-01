#nullable disable
using System;
using System.Collections.Generic;

namespace OrphanageHome.Models;

public partial class AdoptionApplication
{
    public int ApplicationId { get; set; }

    public int ApplicantUserId { get; set; }

    public int ChildId { get; set; }

    public string Status { get; set; }

    public DateTime SubmittedAt { get; set; }

    public DateTime? DecisionDate { get; set; }

    public virtual User ApplicantUser { get; set; }

    public virtual Child Child { get; set; }
}