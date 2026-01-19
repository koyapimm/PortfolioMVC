using System;
using System.Collections.Generic;

namespace PortfolioMVC.Models;

public partial class PhoneNumbersTable
{
    public int PhoneNumberId { get; set; }

    public int? PersonId { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Label { get; set; }

    public virtual PersonsTable? Person { get; set; }
}
