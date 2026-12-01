#nullable disable
using Microsoft.EntityFrameworkCore;
using OrphanageHome.Models;
using OrphanageHomeSystem.Models;
using System;
using System.Collections.Generic;

namespace OrphanageHome.Data;

public partial class OrphanageHomeContext : DbContext
{
    public OrphanageHomeContext(DbContextOptions<OrphanageHomeContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AdoptionApplication> AdoptionApplications { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<Child> Children { get; set; }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<Donation> Donations { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<Visit> Visits { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdoptionApplication>(entity =>
        {
            entity.HasKey(e => e.ApplicationId);

            entity.HasIndex(e => e.ApplicantUserId, "IX_AdoptApp_ApplicantUserId");

            entity.HasIndex(e => e.ChildId, "IX_AdoptApp_ChildId");

            entity.HasIndex(e => e.Status, "IX_AdoptApp_Status");

            entity.Property(e => e.DecisionDate).HasPrecision(0);
            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Submitted")
                .HasAnnotation("Relational:DefaultConstraintName", "DF_AdoptApp_Status");
            entity.Property(e => e.SubmittedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasAnnotation("Relational:DefaultConstraintName", "DF_AdoptApp_Submitted");

            entity.HasOne(d => d.ApplicantUser).WithMany(p => p.AdoptionApplications)
                .HasForeignKey(d => d.ApplicantUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AdoptApp_Users");

            entity.HasOne(d => d.Child).WithMany(p => p.AdoptionApplications)
                .HasForeignKey(d => d.ChildId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AdoptApp_Children");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasIndex(e => new { e.EntityName, e.EntityId }, "IX_AuditLogs_Entity");

            entity.HasIndex(e => e.Timestamp, "IX_AuditLogs_Timestamp").IsDescending();

            entity.HasIndex(e => e.UserId, "IX_AuditLogs_UserId");

            entity.Property(e => e.Action)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EntityId)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.EntityName)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Timestamp)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasAnnotation("Relational:DefaultConstraintName", "DF_AuditLogs_Timestamp");

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_AuditLogs_Users");
        });

        modelBuilder.Entity<Child>(entity =>
        {
            entity.HasIndex(e => new { e.LastName, e.FirstName }, "IX_Children_LastName");

            entity.HasIndex(e => e.Status, "IX_Children_Status");

            entity.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Active")
                .HasAnnotation("Relational:DefaultConstraintName", "DF_Children_Status");
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasIndex(e => new { e.EntityType, e.EntityId }, "IX_Documents_Entity");

            entity.HasIndex(e => e.StorageKey, "UQ_Documents_StorageKey").IsUnique();

            entity.Property(e => e.EntityType)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.FileName)
                .IsRequired()
                .HasMaxLength(260);
            entity.Property(e => e.StorageKey)
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(e => e.UploadedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasAnnotation("Relational:DefaultConstraintName", "DF_Documents_UploadedAt");
        });

        modelBuilder.Entity<Donation>(entity =>
        {
            entity.HasIndex(e => new { e.DonationDate, e.Status }, "IX_Donations_Date_Status");

            entity.HasIndex(e => e.DonorUserId, "IX_Donations_DonorUserId");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DonationDate)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasAnnotation("Relational:DefaultConstraintName", "DF_Donations_Date");
            entity.Property(e => e.Notes).HasMaxLength(2000);
            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Pending")
                .HasAnnotation("Relational:DefaultConstraintName", "DF_Donations_Status");
            entity.Property(e => e.Type)
                .IsRequired()
                .HasMaxLength(30);

            entity.HasOne(d => d.DonorUser).WithMany(p => p.Donations)
                .HasForeignKey(d => d.DonorUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Donations_Users");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_Roles_Name").IsUnique();

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email, "UQ_Users_Email").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasAnnotation("Relational:DefaultConstraintName", "DF_Users_CreatedAt");
            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(256);
            entity.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasAnnotation("Relational:DefaultConstraintName", "DF_Users_IsActive");
            entity.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.PasswordHash)
                .IsRequired()
                .HasMaxLength(512);
        });

        modelBuilder.Entity<UserRole>(entity =>
            {
                entity.ToTable("UserRoles");

                entity.HasKey(ur => new { ur.UserId, ur.RoleId });

                entity.HasOne(ur => ur.User)
                      .WithMany(u => u.UserRoles)
                      .HasForeignKey(ur => ur.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ur => ur.Role)
                      .WithMany(r => r.UserRoles)
                      .HasForeignKey(ur => ur.RoleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

        modelBuilder.Entity<Visit>(entity =>
        {
            entity.HasIndex(e => new { e.Status, e.VisitDate }, "IX_Visits_Status_Date");

            entity.HasIndex(e => e.VisitorUserId, "IX_Visits_VisitorUserId");

            entity.Property(e => e.Notes).HasMaxLength(2000);
            entity.Property(e => e.Purpose).HasMaxLength(500);
            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Pending")
                .HasAnnotation("Relational:DefaultConstraintName", "DF_Visits_Status");
            entity.Property(e => e.VisitDate).HasPrecision(0);

            entity.HasOne(d => d.VisitorUser).WithMany(p => p.Visits)
                .HasForeignKey(d => d.VisitorUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Visits_Users");
        });

        OnModelCreatingPartial(modelBuilder);
    }


    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}