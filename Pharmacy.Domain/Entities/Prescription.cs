using Pharmacy.Domain.Enums;

namespace Pharmacy.Domain.Entities
{
    public class Prescription
    {
        public Guid Id { get; set; }
        public string PrescriptionCode { get; set; } = string.Empty;
        public Guid PatientId { get; set; }
        public User Patient { get; set; } = null!;
        public Guid DoctorId { get; set; }
        public User Doctor { get; set; } = null!;
        public PrescriptionStatus Status { get; set; } = PrescriptionStatus.Active;
        public PrescriptionType Type { get; set; }
        public DateTimeOffset IssuedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateOnly ValidUntil { get; set; }
        public string? Notes { get; set; }
        public ICollection<PrescriptionItem> Items { get; set; } = [];
    }
}
