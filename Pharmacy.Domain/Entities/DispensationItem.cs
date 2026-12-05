

namespace Pharmacy.Domain.Entities
{
    public class DispensationItem
    {
        public Guid Id { get; set; }
        public Guid DispensationId { get; set; }
        public Guid MedicationBatchId { get; set; }
        public MedicationBatch MedicationBatch { get; set; } = null!;
        public Guid? PrescriptionItemId { get; set; }
        public PrescriptionItem? PrescriptionItem { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
