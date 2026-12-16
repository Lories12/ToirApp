using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class EquipmentModel
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Manufacturer { get; set; }

    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();

    public virtual ICollection<MaintenanceNorm> MaintenanceNorms { get; set; } = new List<MaintenanceNorm>();
}
