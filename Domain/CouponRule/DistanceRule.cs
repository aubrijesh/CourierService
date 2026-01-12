using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryPackage.Domain.CouponRule
{
    public sealed class DistanceRule : ICouponRule
    {
        public int Min { get; }
        public int Max { get; }

        public DistanceRule(int min, int max)
        {
            Min = min;
            Max = max;
        }

        public bool IsSatisfiedBy(Package package)
        {
            return package.Distance >= Min && package.Distance <= Max;
        }
    }
}

