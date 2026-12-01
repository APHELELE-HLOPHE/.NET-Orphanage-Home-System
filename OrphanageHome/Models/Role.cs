#nullable disable
using OrphanageHomeSystem.Models;
using System;
using System.Collections.Generic;

namespace OrphanageHome.Models;

public partial class Role
{
    public int RoleId { get; set; }

    public string Name { get; set; }
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}