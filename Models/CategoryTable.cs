using System;
using System.Collections.Generic;

namespace PortfolioMVC.Models;

public partial class CategoryTable
{
    public int CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public virtual ICollection<ProjectTable> ProjectTables { get; set; } = new List<ProjectTable>();
}
