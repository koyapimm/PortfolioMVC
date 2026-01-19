using System;
using System.Collections.Generic;

namespace PortfolioMVC.Models;

public partial class ServicesTable
{
    public int ServiceId { get; set; }

    public int? PersonId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? IconUrl { get; set; }

    public virtual PersonsTable? Person { get; set; }
}
