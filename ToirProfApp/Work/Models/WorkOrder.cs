using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class WorkOrder
{
    public long Id { get; set; }

    public string Number { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string Priority { get; set; } = null!;

    public short StatusId { get; set; }

    public long EquipmentId { get; set; }

    public long? ScheduleId { get; set; }

    public short? MaintenanceTypeId { get; set; }

    public long MasterId { get; set; }

    public long CreatedBy { get; set; }

    public short? FailureCauseId { get; set; }

    public string Description { get; set; } = null!;

    public string? FailureReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? PlannedStart { get; set; }

    public DateTime? PlannedEnd { get; set; }

    public DateTime? ActualStart { get; set; }

    public DateTime? ActualEnd { get; set; }

    public string? CompletionReport { get; set; }

    public decimal? DowntimeHours { get; set; }

    public DateTime? ClosedAt { get; set; }

    public long? ClosedBy { get; set; }

    public string? CancelReason { get; set; }

    public virtual User? ClosedByNavigation { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Equipment Equipment { get; set; } = null!;

    public virtual ICollection<EquipmentStatusHistory> EquipmentStatusHistories { get; set; } = new List<EquipmentStatusHistory>();

    public virtual FailureCause? FailureCause { get; set; }

    public virtual MaintenanceType? MaintenanceType { get; set; }

    public virtual User Master { get; set; } = null!;

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual MaintenanceSchedule? Schedule { get; set; }

    public virtual WorkOrderStatus Status { get; set; } = null!;

    public virtual WorkOrderAssignment? WorkOrderAssignment { get; set; }

    public virtual ICollection<WorkOrderAttachment> WorkOrderAttachments { get; set; } = new List<WorkOrderAttachment>();

    public virtual ICollection<WorkOrderMaterial> WorkOrderMaterials { get; set; } = new List<WorkOrderMaterial>();

    public virtual ICollection<WorkOrderStatusHistory> WorkOrderStatusHistories { get; set; } = new List<WorkOrderStatusHistory>();
}
