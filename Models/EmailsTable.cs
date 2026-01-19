using System;
using System.Collections.Generic;

namespace PortfolioMVC.Models;

public partial class EmailsTable
{
    public int? EmailId { get; set; }

    public int? PersonId { get; set; }

    public string? Email { get; set; }

    public virtual PersonsTable? Person { get; set; }
}
