using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PortfolioMVC.Models;

public partial class PortfolioContext : DbContext
{
    public PortfolioContext()
    {
    }

    public PortfolioContext(DbContextOptions<PortfolioContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ArticlesTable> ArticlesTables { get; set; }

    public virtual DbSet<AwardsTable> AwardsTables { get; set; }

    public virtual DbSet<CategoryTable> CategoryTables { get; set; }

    public virtual DbSet<CertificateTable> CertificateTables { get; set; }

    public virtual DbSet<EducationTable> EducationTables { get; set; }

    public virtual DbSet<EmailsTable> EmailsTables { get; set; }

    public virtual DbSet<ExperienceTable> ExperienceTables { get; set; }

    public virtual DbSet<MessagesTable> MessagesTables { get; set; }

    public virtual DbSet<PersonsTable> PersonsTables { get; set; }

    public virtual DbSet<PhoneNumbersTable> PhoneNumbersTables { get; set; }

    public virtual DbSet<ProjectTable> ProjectTables { get; set; }

    public virtual DbSet<ServicesTable> ServicesTables { get; set; }

    public virtual DbSet<SkillsTable> SkillsTables { get; set; }

    public virtual DbSet<SocialLinksTable> SocialLinksTables { get; set; }

    public virtual DbSet<TestimonialsTable> TestimonialsTables { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-AG1LISE\\SQLEXPRESS;Database=PortfolyoDb;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ArticlesTable>(entity =>
        {
            entity.HasKey(e => e.ArticleId);

            entity.ToTable("ArticlesTable");

            entity.Property(e => e.ArticleId).HasColumnName("ArticleID");
            entity.Property(e => e.ContentUrl)
                .HasMaxLength(500)
                .HasColumnName("ContentURL");
            entity.Property(e => e.ImageUrl)
                .HasMaxLength(500)
                .HasColumnName("ImageURL");
            entity.Property(e => e.PersonId).HasColumnName("PersonID");
            entity.Property(e => e.ShortDescription)
                .HasMaxLength(200)
                .IsFixedLength();
            entity.Property(e => e.Title).HasMaxLength(100);

            entity.HasOne(d => d.Person).WithMany(p => p.ArticlesTables)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_ArticlesTable_PersonsTable");
        });

        modelBuilder.Entity<AwardsTable>(entity =>
        {
            entity.HasKey(e => e.AwardId);

            entity.ToTable("AwardsTable");

            entity.Property(e => e.AwardId).HasColumnName("AwardID");
            entity.Property(e => e.AwardFrom).HasMaxLength(200);
            entity.Property(e => e.AwardTitle).HasMaxLength(100);
            entity.Property(e => e.PersonId).HasColumnName("PersonID");

            entity.HasOne(d => d.Person).WithMany(p => p.AwardsTables)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_AwardsTable_PersonsTable");
        });

        modelBuilder.Entity<CategoryTable>(entity =>
        {
            entity.HasKey(e => e.CategoryId);

            entity.ToTable("CategoryTable");

            entity.Property(e => e.CategoryId).HasColumnName("categoryID");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(100)
                .IsFixedLength();
        });

        modelBuilder.Entity<CertificateTable>(entity =>
        {
            entity.HasKey(e => e.CertificateId);

            entity.ToTable("CertificateTable");

            entity.Property(e => e.CertificateId).HasColumnName("CertificateID");
            entity.Property(e => e.CertificateFrom).HasMaxLength(100);
            entity.Property(e => e.CertificateName).HasMaxLength(200);
            entity.Property(e => e.PersonId).HasColumnName("PersonID");

            entity.HasOne(d => d.Person).WithMany(p => p.CertificateTables)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_CertificateTable_PersonsTable");
        });

        modelBuilder.Entity<EducationTable>(entity =>
        {
            entity.HasKey(e => e.EducationId);

            entity.ToTable("EducationTable");

            entity.Property(e => e.EducationId).HasColumnName("EducationID");
            entity.Property(e => e.EducationSchool)
                .HasMaxLength(200)
                .IsFixedLength();
            entity.Property(e => e.EducationTitle).HasMaxLength(200);
            entity.Property(e => e.PersonId).HasColumnName("PersonID");

            entity.HasOne(d => d.Person).WithMany(p => p.EducationTables)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_EducationTable_PersonsTable");
        });

        modelBuilder.Entity<EmailsTable>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("EmailsTable");

            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EmailId).HasColumnName("EmailID");
            entity.Property(e => e.PersonId).HasColumnName("PersonID");

            entity.HasOne(d => d.Person).WithMany()
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_EmailsTable_PersonsTable");
        });

        modelBuilder.Entity<ExperienceTable>(entity =>
        {
            entity.HasKey(e => e.ExperienceId);

            entity.ToTable("ExperienceTable");

            entity.Property(e => e.ExperienceId).HasColumnName("ExperienceID");
            entity.Property(e => e.Company).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.PersonId).HasColumnName("PersonID");
            entity.Property(e => e.Title).HasMaxLength(100);

            entity.HasOne(d => d.Person).WithMany(p => p.ExperienceTables)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_ExperienceTable_PersonsTable");
        });

        modelBuilder.Entity<MessagesTable>(entity =>
        {
            entity.HasKey(e => e.MessageId).HasName("PK__Messages__C87C037CD7749660");

            entity.ToTable("MessagesTable");

            entity.Property(e => e.MessageId).HasColumnName("MessageID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.IsRead).HasDefaultValue(false);
            entity.Property(e => e.Subject).HasMaxLength(200);
        });

        modelBuilder.Entity<PersonsTable>(entity =>
        {
            entity.HasKey(e => e.PersonId);

            entity.ToTable("PersonsTable");

            entity.Property(e => e.PersonId).HasColumnName("PersonID");
            entity.Property(e => e.Address).HasMaxLength(100);
            entity.Property(e => e.CvUrl)
                .HasMaxLength(200)
                .HasColumnName("CvURL");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.NameSurname).HasMaxLength(100);
            entity.Property(e => e.PhotoUrl)
                .HasMaxLength(200)
                .HasColumnName("PhotoURL");
            entity.Property(e => e.Title).HasMaxLength(100);
            entity.Property(e => e.WebUrl)
                .HasMaxLength(200)
                .HasColumnName("WebURL");
        });

        modelBuilder.Entity<PhoneNumbersTable>(entity =>
        {
            entity.HasKey(e => e.PhoneNumberId);

            entity.ToTable("PhoneNumbersTable");

            entity.Property(e => e.PhoneNumberId).HasColumnName("PhoneNumberID");
            entity.Property(e => e.Label).HasMaxLength(50);
            entity.Property(e => e.PersonId).HasColumnName("PersonID");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.Person).WithMany(p => p.PhoneNumbersTables)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_PhoneNumbersTable_PersonsTable");
        });

        modelBuilder.Entity<ProjectTable>(entity =>
        {
            entity.HasKey(e => e.ProjectId);

            entity.ToTable("ProjectTable");

            entity.Property(e => e.ProjectId).HasColumnName("ProjectID");
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.ImageUrl)
                .HasMaxLength(200)
                .HasColumnName("ImageURL");
            entity.Property(e => e.PersonId).HasColumnName("PersonID");
            entity.Property(e => e.Title).HasMaxLength(50);

            entity.HasOne(d => d.Person).WithMany(p => p.ProjectTables)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_ProjectTable_CategoryTable");

            entity.HasOne(d => d.Person).WithMany(p => p.ProjectTables)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_ProjectTable_PersonsTable");
        });

        modelBuilder.Entity<ServicesTable>(entity =>
        {
            entity.HasKey(e => e.ServiceId);

            entity.ToTable("ServicesTable");

            entity.Property(e => e.ServiceId).HasColumnName("ServiceID");
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.IconUrl)
                .HasMaxLength(500)
                .HasColumnName("IconURL");
            entity.Property(e => e.PersonId).HasColumnName("PersonID");
            entity.Property(e => e.Title).HasMaxLength(50);

            entity.HasOne(d => d.Person).WithMany(p => p.ServicesTables)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_ServicesTable_PersonsTable");
        });

        modelBuilder.Entity<SkillsTable>(entity =>
        {
            entity.HasKey(e => e.SkillId);

            entity.ToTable("SkillsTable");

            entity.Property(e => e.SkillId).HasColumnName("SkillID");
            entity.Property(e => e.PersonId).HasColumnName("PersonID");
            entity.Property(e => e.SkillName).HasMaxLength(60);

            entity.HasOne(d => d.Person).WithMany(p => p.SkillsTables)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_SkillsTable_PersonsTable");
        });

        modelBuilder.Entity<SocialLinksTable>(entity =>
        {
            entity.HasKey(e => e.SocialLinkId);

            entity.ToTable("SocialLinksTable");

            entity.Property(e => e.SocialLinkId).HasColumnName("SocialLinkID");
            entity.Property(e => e.IkonUrl)
                .HasMaxLength(500)
                .HasColumnName("IkonURL");
            entity.Property(e => e.PersonId).HasColumnName("PersonID");
            entity.Property(e => e.PlatformName)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.Url)
                .HasMaxLength(200)
                .HasColumnName("URL");

            entity.HasOne(d => d.Person).WithMany(p => p.SocialLinksTables)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_SocialLinksTable_PersonsTable");
        });

        modelBuilder.Entity<TestimonialsTable>(entity =>
        {
            entity.HasKey(e => e.TestimonialId);

            entity.ToTable("TestimonialsTable");

            entity.Property(e => e.TestimonialId).HasColumnName("TestimonialID");
            entity.Property(e => e.AuthorName).HasMaxLength(50);
            entity.Property(e => e.AuthorTitle).HasMaxLength(50);
            entity.Property(e => e.ImageUrl)
                .HasMaxLength(500)
                .HasColumnName("ImageURL");
            entity.Property(e => e.PersonId).HasColumnName("PersonID");
            entity.Property(e => e.Text).HasMaxLength(500);

            entity.HasOne(d => d.Person).WithMany(p => p.TestimonialsTables)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_TestimonialsTable_PersonsTable");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
