using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class MaintenanceNorm
{
    public long Id { get; set; }

    public long ModelId { get; set; }

    public short MaintenanceTypeId { get; set; }

    public decimal DurationHMin { get; set; }

    public decimal DurationHMax { get; set; }

    public virtual MaintenanceType MaintenanceType { get; set; } = null!;

    public virtual EquipmentModel Model { get; set; } = null!;
}
