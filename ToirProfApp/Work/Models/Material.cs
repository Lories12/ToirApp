using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class Material
{
    public long Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public short UnitId { get; set; }

    public decimal StockQty { get; set; }

    public decimal MinStockQty { get; set; }

    public long WarehouseId { get; set; }

    public string? ShelfCell { get; set; }

    public decimal UnitPrice { get; set; }

    public long? SupplierId { get; set; }

    public bool IsActive { get; set; }

    public virtual Supplier? Supplier { get; set; }

    public virtual Unit Unit { get; set; } = null!;

    public virtual Warehouse Warehouse { get; set; } = null!;

    public virtual ICollection<WorkOrderMaterial> WorkOrderMaterials { get; set; } = new List<WorkOrderMaterial>();
}
