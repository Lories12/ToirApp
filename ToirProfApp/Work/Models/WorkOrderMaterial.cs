using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class WorkOrderMaterial
{
    public long Id { get; set; }

    public long WorkOrderId { get; set; }

    public long MaterialId { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public string? Comment { get; set; }

    public long WrittenOffBy { get; set; }

    public DateTime WrittenOffAt { get; set; }

    public virtual Material Material { get; set; } = null!;

    public virtual WorkOrder WorkOrder { get; set; } = null!;

    public virtual User WrittenOffByNavigation { get; set; } = null!;
}
