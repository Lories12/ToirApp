using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class User
{
    public long Id { get; set; }

    public short RoleId { get; set; }

    public long? WorkshopId { get; set; }

    public long? TeamId { get; set; }

    public bool IsTeamLead { get; set; }

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string PasswordHash { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime RegisteredAt { get; set; }

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual ICollection<Equipment> EquipmentCreatedByNavigations { get; set; } = new List<Equipment>();

    public virtual ICollection<EquipmentStatusHistory> EquipmentStatusHistories { get; set; } = new List<EquipmentStatusHistory>();

    public virtual ICollection<Equipment> EquipmentUpdatedByNavigations { get; set; } = new List<Equipment>();

    public virtual ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; } = new List<MaintenanceSchedule>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    public virtual ICollection<ReportLink> ReportLinks { get; set; } = new List<ReportLink>();

    public virtual Role Role { get; set; } = null!;

    public virtual RepairTeam? Team { get; set; }

    public virtual ICollection<WorkOrderAssignment> WorkOrderAssignments { get; set; } = new List<WorkOrderAssignment>();

    public virtual ICollection<WorkOrderAttachment> WorkOrderAttachments { get; set; } = new List<WorkOrderAttachment>();

    public virtual ICollection<WorkOrder> WorkOrderClosedByNavigations { get; set; } = new List<WorkOrder>();

    public virtual ICollection<WorkOrder> WorkOrderCreatedByNavigations { get; set; } = new List<WorkOrder>();

    public virtual ICollection<WorkOrder> WorkOrderMasters { get; set; } = new List<WorkOrder>();

    public virtual ICollection<WorkOrderMaterial> WorkOrderMaterials { get; set; } = new List<WorkOrderMaterial>();

    public virtual ICollection<WorkOrderStatusHistory> WorkOrderStatusHistories { get; set; } = new List<WorkOrderStatusHistory>();

    public virtual Workshop? Workshop { get; set; }
}
