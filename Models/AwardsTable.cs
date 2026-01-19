using System;
using System.Collections.Generic;

namespace PortfolioMVC.Models;

public partial class AwardsTable
{
    public int AwardId { get; set; }

    public int? PersonId { get; set; }

    public string? AwardTitle { get; set; }

    public string? AwardFrom { get; set; }

    public int? AwardYear { get; set; }

    public virtual PersonsTable? Person { get; set; }
}
