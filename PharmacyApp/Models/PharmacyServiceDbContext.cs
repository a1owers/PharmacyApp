using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PharmacyApp.Models;

public partial class PharmacyServiceDbContext : DbContext
{
    public PharmacyServiceDbContext()
    {
    }

    public PharmacyServiceDbContext(DbContextOptions<PharmacyServiceDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Medicine> Medicines { get; set; }

    public virtual DbSet<Pharmacy> Pharmacies { get; set; }

    public virtual DbSet<Stock> Stocks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=PharmacyServiceDB;Trusted_Connection=True; Encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Medicine>(entity =>
        {
            entity.HasKey(e => e.MedicineId).HasName("PK__Medicine__4F21289063008BFF");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Dosage).HasMaxLength(50);
            entity.Property(e => e.MedGroup).HasMaxLength(50);
            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<Pharmacy>(entity =>
        {
            entity.HasKey(e => e.PharmacyId).HasName("PK__Pharmaci__BD9D2AAEB641DCCD");

            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.ManagerLastName).HasMaxLength(100);
            entity.Property(e => e.Number).HasMaxLength(10);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<Stock>(entity =>
        {
            entity.HasKey(e => e.StockId).HasName("PK__Stocks__2C83A9C20E8F171B");

            entity.Property(e => e.PackageCount).HasDefaultValue(0);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Medicine).WithMany(p => p.Stocks)
                .HasForeignKey(d => d.MedicineId)
                .HasConstraintName("FK_Stock_Medicine");

            entity.HasOne(d => d.Pharmacy).WithMany(p => p.Stocks)
                .HasForeignKey(d => d.PharmacyId)
                .HasConstraintName("FK_Stock_Pharmacy");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
