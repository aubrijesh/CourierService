using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeliveryPackage.Domain.CouponRule;

namespace DeliveryPackage.Domain
{

    public static class CouponStore
    {
        public static readonly List<Coupon> Coupons;

        static CouponStore()
        {
            Coupon c1 = new Coupon("OFR001", 10);
            c1.AddRule(new WeightRule(70, 200));
            c1.AddRule(new DistanceRule(0, 200));
            Coupon c2 = new Coupon("OFR002", 7);
            c2.AddRule(new WeightRule(100, 250));
            c2.AddRule(new DistanceRule(50, 150));
            Coupon c3 = new Coupon("OFR003", 5);
            c3.AddRule(new WeightRule(10, 150));
            c3.AddRule(new DistanceRule(50, 250));

            Coupons = new List<Coupon> { c1, c2, c3 };


            //Coupons =
            //[
            //    new("OFR001", 10, 70, 200, 0, 200),
            //    new("OFR002", 7, 100, 250, 50, 150),
            //    new("OFR003", 5, 10, 150, 50, 250)
            //];
        }
        public static Coupon? FindByCode(string code)
        {
            return Coupons.Find(c => c.Code == code);
        }
    }

}
