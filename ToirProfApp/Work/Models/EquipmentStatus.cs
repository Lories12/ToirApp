using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class EquipmentStatus
{
    public short Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();

    public virtual ICollection<EquipmentStatusHistory> EquipmentStatusHistoryNewStatuses { get; set; } = new List<EquipmentStatusHistory>();

    public virtual ICollection<EquipmentStatusHistory> EquipmentStatusHistoryOldStatuses { get; set; } = new List<EquipmentStatusHistory>();
}
