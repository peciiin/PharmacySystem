

namespace Pharmacy.Domain.Entities
{
    public class Dispensation
    {
        public Guid Id { get; set; }
        public Guid PharmacistId { get; set; }
        public User Pharmacist { get; set; } = null!;
        public DateTimeOffset DispensedAt { get; set; } = DateTimeOffset.UtcNow;
        public decimal TotalPrice { get; set; }
        public ICollection<DispensationItem> Items { get; set; } = [];
    }
}
