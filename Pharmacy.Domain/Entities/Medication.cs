using Pharmacy.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy.Domain.Entities
{
    public class Medication
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ActiveSubstance { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? SuklCode { get; set; }
        public MeasurementUnit MeasurementUnit { get; set; }
        public MedicationSaleType SaleType { get; set; }
        public decimal? MinimalStorageLevel { get; set; }
        public bool IsControlledSubstance { get; set; }
    }
}
