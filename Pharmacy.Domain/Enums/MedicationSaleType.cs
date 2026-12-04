using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy.Domain.Enums
{
    public enum MedicationSaleType
    {
        OverTheCounter = 1,
        Prescription = 2,
        RawMaterial = 3,
        IndividuallyPrepared = 4
    }
}
