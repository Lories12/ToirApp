using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class EquipmentStatusHistory
{
    public long Id { get; set; }

    public long EquipmentId { get; set; }

    public short? OldStatusId { get; set; }

    public short NewStatusId { get; set; }

    public DateTime ChangedAt { get; set; }

    public long? ChangedBy { get; set; }

    public long? WorkOrderId { get; set; }

    public virtual User? ChangedByNavigation { get; set; }

    public virtual Equipment Equipment { get; set; } = null!;

    public virtual EquipmentStatus NewStatus { get; set; } = null!;

    public virtual EquipmentStatus? OldStatus { get; set; }

    public virtual WorkOrder? WorkOrder { get; set; }
}
