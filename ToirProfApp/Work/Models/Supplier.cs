using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class Supplier
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Contacts { get; set; }

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
