#nullable disable
using System;
using System.Collections.Generic;

namespace OrphanageHome.Models;

public partial class Child
{
    public int ChildId { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public DateOnly DateOfBirth { get; set; }

    public string Status { get; set; }

    public DateOnly AdmissionDate { get; set; }

    public virtual ICollection<AdoptionApplication> AdoptionApplications { get; set; } = new List<AdoptionApplication>();
}