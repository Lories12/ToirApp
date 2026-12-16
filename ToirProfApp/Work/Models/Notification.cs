using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class Notification
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string Type { get; set; } = null!;

    public string Message { get; set; } = null!;

    public long? WorkOrderId { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual WorkOrder? WorkOrder { get; set; }
}
