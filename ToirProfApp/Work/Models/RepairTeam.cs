using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class RepairTeam
{
    public long Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public short SpecializationId { get; set; }

    public long? WorkshopId { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; } = new List<MaintenanceSchedule>();

    public virtual TeamSpecialization Specialization { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();

    public virtual ICollection<WorkOrderAssignment> WorkOrderAssignments { get; set; } = new List<WorkOrderAssignment>();

    public virtual Workshop? Workshop { get; set; }
}
