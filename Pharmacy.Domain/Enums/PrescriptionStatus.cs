using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy.Domain.Enums
{
    public enum PrescriptionStatus
    {
        Active = 1,
        PartiallyDispensed = 2,
        FullyDispensed = 3,
        Expired = 4,
        Cancelled = 5,
    }
}
