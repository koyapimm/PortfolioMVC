using System;
using System.Collections.Generic;

namespace PortfolioMVC.Models;

public partial class EducationTable
{
    public int EducationId { get; set; }

    public int? PersonId { get; set; }

    public string? EducationTitle { get; set; }

    public string? EducationSchool { get; set; }

    public int? EducationStart { get; set; }

    public int? EducationEnd { get; set; }

    public virtual PersonsTable? Person { get; set; }
}
