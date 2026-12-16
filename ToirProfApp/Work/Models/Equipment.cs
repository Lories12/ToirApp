using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class Equipment
{
    public long Id { get; set; }

    public string InventoryNumber { get; set; } = null!;

    public string Name { get; set; } = null!;

    public long ModelId { get; set; }

    public string? SerialNumber { get; set; }

    public long WorkshopId { get; set; }

    public short StatusId { get; set; }

    public DateOnly CommissionedDate { get; set; }

    public DateOnly? PutIntoOperationDate { get; set; }

    public DateOnly? DecommissionedDate { get; set; }

    public short? WarrantyMonths { get; set; }

    public string? PassportUrl { get; set; }

    public bool IsCritical { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public long? CreatedBy { get; set; }

    public DateTime UpdatedAt { get; set; }

    public long? UpdatedBy { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual ICollection<EquipmentStatusHistory> EquipmentStatusHistories { get; set; } = new List<EquipmentStatusHistory>();

    public virtual ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; } = new List<MaintenanceSchedule>();

    public virtual EquipmentModel Model { get; set; } = null!;

    public virtual EquipmentStatus Status { get; set; } = null!;

    public virtual User? UpdatedByNavigation { get; set; }

    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();

    public virtual Workshop Workshop { get; set; } = null!;
}
