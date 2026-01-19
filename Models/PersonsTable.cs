using System;
using System.Collections.Generic;

namespace PortfolioMVC.Models;

public partial class PersonsTable
{
    public int PersonId { get; set; }

    public string? NameSurname { get; set; }

    public string? Title { get; set; }

    public string? PhotoUrl { get; set; }

    public string? Description { get; set; }

    public string? Address { get; set; }

    public string? WebUrl { get; set; }

    public string? CvUrl { get; set; }

    public virtual ICollection<ArticlesTable> ArticlesTables { get; set; } = new List<ArticlesTable>();

    public virtual ICollection<AwardsTable> AwardsTables { get; set; } = new List<AwardsTable>();

    public virtual ICollection<CertificateTable> CertificateTables { get; set; } = new List<CertificateTable>();

    public virtual ICollection<EducationTable> EducationTables { get; set; } = new List<EducationTable>();

    public virtual ICollection<ExperienceTable> ExperienceTables { get; set; } = new List<ExperienceTable>();

    public virtual ICollection<PhoneNumbersTable> PhoneNumbersTables { get; set; } = new List<PhoneNumbersTable>();

    public virtual ICollection<ProjectTable> ProjectTables { get; set; } = new List<ProjectTable>();

    public virtual ICollection<ServicesTable> ServicesTables { get; set; } = new List<ServicesTable>();

    public virtual ICollection<SkillsTable> SkillsTables { get; set; } = new List<SkillsTable>();

    public virtual ICollection<SocialLinksTable> SocialLinksTables { get; set; } = new List<SocialLinksTable>();

    public virtual ICollection<TestimonialsTable> TestimonialsTables { get; set; } = new List<TestimonialsTable>();
}
