using System;
using System.Collections.Generic;

namespace PortfolioMVC.Models;

public partial class TestimonialsTable
{
    public int TestimonialId { get; set; }

    public int? PersonId { get; set; }

    public string? Text { get; set; }

    public string? AuthorName { get; set; }

    public string? AuthorTitle { get; set; }

    public string? ImageUrl { get; set; }

    public virtual PersonsTable? Person { get; set; }
}
