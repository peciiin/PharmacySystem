using Pharmacy.Domain.Entity;
using Pharmacy.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy.Domain.Entities
{
    public class Prescription
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public User Patient { get; set; } = null!;
        public Guid DoctorId { get; set; }
        public User Doctor { get; set; } = null!;
        public PrescriptionStatus PrescriptionStatus { get; set; } = PrescriptionStatus.Active;
        public PrescriptionType PrescriptionType { get; set; }
        public DateTimeOffset IssuedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset ValidUntil { get; set; }
        public string? Notes { get; set; }

    }
}
