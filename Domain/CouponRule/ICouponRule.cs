using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryPackage.Domain.CouponRule
{
    public interface ICouponRule
    {
        bool IsSatisfiedBy(Package package);
    }
}
