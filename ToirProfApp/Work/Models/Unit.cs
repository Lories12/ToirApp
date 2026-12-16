using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class Unit
{
    public short Id { get; set; }

    public string ShortName { get; set; } = null!;

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
