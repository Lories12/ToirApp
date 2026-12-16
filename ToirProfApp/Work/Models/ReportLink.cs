using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class ReportLink
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string ReportType { get; set; } = null!;

    public string Params { get; set; } = null!;

    public string Token { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public virtual User User { get; set; } = null!;
}
