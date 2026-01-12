using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryPackage.Domain.CouponRule
{
    public sealed class WeightRule : ICouponRule
    {
        public int Min { get; }
        public int Max { get; }

        public WeightRule(int min, int max)
        {
            Min = min;
            Max = max;
        }

        public bool IsSatisfiedBy(Package package)
        {
            return package.Weight >= Min && package.Weight <= Max;
        }
    }
}
