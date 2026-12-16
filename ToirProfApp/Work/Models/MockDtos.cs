namespace Work.Models;

public sealed class EquipmentDto
{
    public string InventoryNumber { get; set; } = "";
    public string Name { get; set; } = "";
    public string Model { get; set; } = "";
    public string Location { get; set; } = "";
    public DateTime CommissionedAt { get; set; }
    public DateTime? LastMaintenanceAt { get; set; }
    public string Status { get; set; } = "";
}

public sealed class WorkOrderDto
{
    public string Number { get; set; } = "";
    public string EquipmentName { get; set; } = "";
    public string MaintenanceType { get; set; } = "";
    public string Description { get; set; } = "";
    public string Priority { get; set; } = "";
    public string Status { get; set; } = "";
    public string StatusCode { get; set; } = "";
    public string TeamName { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime? PlannedEndAt { get; set; }
}

public sealed class ScheduleDto
{
    public DateTime PlannedDate { get; set; }
    public string EquipmentName { get; set; } = "";
    public string MaintenanceType { get; set; } = "";
    public string TeamName { get; set; } = "";
    public string Status { get; set; } = "";
}

public sealed class MaterialDto
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";
    public decimal StockBalance { get; set; }
    public decimal MinimumBalance { get; set; }
    public string WarehouseName { get; set; } = "";
    public string StockStatus { get; set; } = "";
}

public sealed class TeamDto
{
    public string Name { get; set; } = "";
    public string Specialization { get; set; } = "";
    public int MemberCount { get; set; }
    public int ActiveWorkOrders { get; set; }
    public int LoadPercent { get; set; }
}

public sealed class ReportMetricDto
{
    public string Metric { get; set; } = "";
    public string Value { get; set; } = "";
    public string Change { get; set; } = "";
}
