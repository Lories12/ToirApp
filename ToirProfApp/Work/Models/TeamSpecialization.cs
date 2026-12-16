using System;
using System.Collections.Generic;

namespace Work.Models;

public partial class TeamSpecialization
{
    public short Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<RepairTeam> RepairTeams { get; set; } = new List<RepairTeam>();
}
