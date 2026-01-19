using System;
using System.Collections.Generic;

namespace PortfolioMVC.Models;

public partial class SocialLinksTable
{
    public int SocialLinkId { get; set; }

    public int? PersonId { get; set; }

    public string? PlatformName { get; set; }

    public string? Url { get; set; }

    public string? IkonUrl { get; set; }

    public virtual PersonsTable? Person { get; set; }
}
