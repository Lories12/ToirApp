using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class WorkOrderAssignment
{
    public long Id { get; set; }

    public long WorkOrderId { get; set; }

    public long TeamId { get; set; }

    public long AssignedBy { get; set; }

    public DateTime AssignedAt { get; set; }

    public DateTime PeriodStart { get; set; }

    public DateTime PeriodEnd { get; set; }

    public bool IsActive { get; set; }

    public virtual User AssignedByNavigation { get; set; } = null!;

    public virtual RepairTeam Team { get; set; } = null!;

    public virtual WorkOrder WorkOrder { get; set; } = null!;
}
