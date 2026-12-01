#nullable disable
using System;
using System.Collections.Generic;

namespace OrphanageHome.Models;

public partial class AuditLog
{
    public long AuditLogId { get; set; }

    public int? UserId { get; set; }

    public string Action { get; set; }

    public string EntityName { get; set; }

    public string EntityId { get; set; }

    public DateTime Timestamp { get; set; }

    public string Details { get; set; }

    public virtual User User { get; set; }
}