using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class Warehouse
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public long? WorkshopId { get; set; }

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();

    public virtual Workshop? Workshop { get; set; }
}
