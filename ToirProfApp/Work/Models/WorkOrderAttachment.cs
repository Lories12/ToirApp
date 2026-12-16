using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class WorkOrderAttachment
{
    public long Id { get; set; }

    public long WorkOrderId { get; set; }

    public string Kind { get; set; } = null!;

    public string FileUrl { get; set; } = null!;

    public long UploadedBy { get; set; }

    public DateTime UploadedAt { get; set; }

    public virtual User UploadedByNavigation { get; set; } = null!;

    public virtual WorkOrder WorkOrder { get; set; } = null!;
}
