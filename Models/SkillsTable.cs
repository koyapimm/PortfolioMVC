using System;
using System.Collections.Generic;

namespace PortfolioMVC.Models;

public partial class SkillsTable
{
    public int SkillId { get; set; }

    public int? PersonId { get; set; }

    public string? SkillName { get; set; }

    public int? SkillDegree { get; set; }

    public virtual PersonsTable? Person { get; set; }
}
