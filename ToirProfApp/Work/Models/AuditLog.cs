using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class AuditLog
{
    public long Id { get; set; }

    public long? UserId { get; set; }

    public string EntityType { get; set; } = null!;

    public long? EntityId { get; set; }

    public string Action { get; set; } = null!;

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User? User { get; set; }
}
