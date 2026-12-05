using Microsoft.EntityFrameworkCore;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Interfaces
{
    public interface IPharmacyDbContext
    { 
        DbSet<Prescription> Prescriptions { get; }
        DbSet<PrescriptionItem> PrescriptionItems { get; }
        DbSet<Dispensation> Dispensations { get; }
        DbSet<DispensationItem> DispensationItems { get; }
        DbSet<Medication> Medications { get; }
        DbSet<MedicationBatch> MedicationBatches { get; }
        DbSet<User> Users { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
