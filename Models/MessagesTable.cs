using System;
using System.Collections.Generic;

namespace PortfolioMVC.Models;

public partial class MessagesTable
{
    public int MessageId { get; set; }

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public string? Subject { get; set; }

    public string? MessageContent { get; set; }

    public DateTime? CreatedAt { get; set; }

    public bool? IsRead { get; set; }
}
