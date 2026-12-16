using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class MaintenanceType
{
    public short Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int? IntervalDays { get; set; }

    public int? IntervalRuntimeHours { get; set; }

    public decimal PlannedDurationH { get; set; }

    public bool RequiresShutdown { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<MaintenanceNorm> MaintenanceNorms { get; set; } = new List<MaintenanceNorm>();

    public virtual ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; } = new List<MaintenanceSchedule>();

    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
