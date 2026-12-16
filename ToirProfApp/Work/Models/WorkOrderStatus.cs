using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class WorkOrderStatus
{
    public short Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public virtual ICollection<WorkOrderStatusHistory> WorkOrderStatusHistoryNewStatuses { get; set; } = new List<WorkOrderStatusHistory>();

    public virtual ICollection<WorkOrderStatusHistory> WorkOrderStatusHistoryOldStatuses { get; set; } = new List<WorkOrderStatusHistory>();

    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();

    public virtual ICollection<WorkOrderStatus> FromStatuses { get; set; } = new List<WorkOrderStatus>();

    public virtual ICollection<WorkOrderStatus> ToStatuses { get; set; } = new List<WorkOrderStatus>();
}
