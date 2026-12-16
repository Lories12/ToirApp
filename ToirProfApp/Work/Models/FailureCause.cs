using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class FailureCause
{
    public short Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
