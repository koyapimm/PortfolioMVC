using System;
using System.Collections.Generic;

namespace PortfolioMVC.Models;

public partial class ArticlesTable
{
    public int ArticleId { get; set; }

    public int? PersonId { get; set; }

    public string? Title { get; set; }

    public string? ImageUrl { get; set; }

    public string? ShortDescription { get; set; }

    public string? ContentUrl { get; set; }

    public DateOnly? Date { get; set; }

    public virtual PersonsTable? Person { get; set; }
}
