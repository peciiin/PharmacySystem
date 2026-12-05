

namespace Pharmacy.Domain.Entities
{
    public class PrescriptionItem
    {
        public Guid Id { get; set; }
        public Guid PrescriptionId { get; set; }
        public Prescription Prescription { get; set; } = null!;
        public Guid MedicationId { get; set; }
        public Medication Medication { get; set; } = null!;
        public decimal PrescribedQuantity { get; set; }
        public decimal DispensedQuantity { get; set; }
        public decimal RemainingQuantity => PrescribedQuantity - DispensedQuantity;
        public string DosageInstructions { get; set; } = string.Empty;
        public string? CustomFormula { get; set; }
    }
}
