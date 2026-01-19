using System;
using System.Collections.Generic;

namespace PortfolioMVC.Models;

public partial class ExperienceTable
{
    public int ExperienceId { get; set; }

    public int? PersonId { get; set; }

    public string? Title { get; set; }

    public string? Company { get; set; }

    public int? StartYear { get; set; }

    public bool? Present { get; set; }

    public int? EndYear { get; set; }

    public string? Description { get; set; }

    public virtual PersonsTable? Person { get; set; }
}
