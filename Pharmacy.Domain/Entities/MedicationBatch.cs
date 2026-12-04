using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy.Domain.Entities
{
    public class MedicationBatch
    {
        public Guid Id { get; set; }
        public Guid MedicationId { get; set; }
        public Medication Medication { get; set; } = null!;
        public string BatchNumber { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public DateOnly ExpirationDate { get; set; }
        public DateTimeOffset ReceivedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
