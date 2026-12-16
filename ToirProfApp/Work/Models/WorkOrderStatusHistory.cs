using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class WorkOrderStatusHistory
{
    public long Id { get; set; }

    public long WorkOrderId { get; set; }

    public short? OldStatusId { get; set; }

    public short NewStatusId { get; set; }

    public long? ChangedBy { get; set; }

    public DateTime ChangedAt { get; set; }

    public string? Comment { get; set; }

    public virtual User? ChangedByNavigation { get; set; }

    public virtual WorkOrderStatus NewStatus { get; set; } = null!;

    public virtual WorkOrderStatus? OldStatus { get; set; }

    public virtual WorkOrder WorkOrder { get; set; } = null!;
}
