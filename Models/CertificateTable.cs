using System;
using System.Collections.Generic;

namespace PortfolioMVC.Models;

public partial class CertificateTable
{
    public int CertificateId { get; set; }

    public int? PersonId { get; set; }

    public string? CertificateName { get; set; }

    public string? CertificateFrom { get; set; }

    public int? CertificateYear { get; set; }

    public virtual PersonsTable? Person { get; set; }
}
