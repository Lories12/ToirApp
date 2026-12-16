using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class Role
{
    public short Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
