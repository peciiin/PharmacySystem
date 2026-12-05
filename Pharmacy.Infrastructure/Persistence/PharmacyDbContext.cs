using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Interfaces;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence;

public class PharmacyDbContext : DbContext, IPharmacyDbContext
{
    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Dispensation> Dispensations => Set<Dispensation>();
    public DbSet<Medication> Medications => Set<Medication>();
    public DbSet<DispensationItem> DispensationItems => Set<DispensationItem>();
    public DbSet<Prescription> Prescriptions => Set<Prescription>();
    public DbSet<PrescriptionItem> PrescriptionItems => Set<PrescriptionItem>();
    public DbSet<MedicationBatch> MedicationBatches => Set<MedicationBatch>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasIndex(u => u.SocialSecurityNumber).IsUnique();
            entity.HasIndex(u => u.PhoneNumber).IsUnique();
        });

        modelBuilder.Entity<Prescription>(entity =>
        {
            entity.HasIndex(p => p.PrescriptionCode).IsUnique();

            entity.HasOne(p => p.Patient)
                .WithMany()
                .HasForeignKey(p => p.PatientId);

            entity.HasOne(p => p.Doctor)
                .WithMany()
                .HasForeignKey(p => p.DoctorId);
        });

        modelBuilder.Entity<Dispensation>(entity =>
        {
            entity.Property(d => d.TotalPrice).HasPrecision(18, 2);

            entity.HasOne(d => d.Pharmacist)
                .WithMany()
                .HasForeignKey(d => d.PharmacistId);
        });

        modelBuilder.Entity<Medication>(entity =>
        {
            entity.HasIndex(m => m.SuklCode).IsUnique();
            entity.Property(m => m.Price).HasPrecision(18, 2);
            entity.Property(m => m.MinimalStorageLevel).HasPrecision(18, 3);
        });

        modelBuilder.Entity<MedicationBatch>(entity =>
        {
            entity.Property(b => b.Quantity).HasPrecision(18, 3);
        });

        modelBuilder.Entity<PrescriptionItem>(entity =>
        {
            entity.Property(pi => pi.PrescribedQuantity).HasPrecision(18, 3);
            entity.Property(pi => pi.DispensedQuantity).HasPrecision(18, 3);
        });

        modelBuilder.Entity<DispensationItem>(entity =>
        {
            entity.Property(di => di.Quantity).HasPrecision(18, 3);
            entity.Property(di => di.UnitPrice).HasPrecision(18, 2);
        });

        foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}