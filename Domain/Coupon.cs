

using DeliveryPackage.Domain.CouponRule;

namespace DeliveryPackage.Domain
{
    //public record Coupon
    //{
    //    public string Code { get; set; }
    //    public decimal DiscountPercentage { get; set; }
    //    public int MinWeight { get; set; }
    //    public int MaxWeight { get; set; }
    //    public int MinDistance { get; set; }
    //    public int MaxDistance { get; set; }

    //    public Coupon(string code, decimal discountPercentage, int minWeight, int maxWeight, int minDistance, int maxDistance)
    //    {
    //        Code = code;
    //        DiscountPercentage = discountPercentage;
    //        MinWeight = minWeight;
    //        MaxWeight = maxWeight;
    //        MinDistance = minDistance;
    //        MaxDistance = maxDistance;
    //    }

    //    public bool IsApplicable(Package package)
    //    {
    //        return package.Weight >= MinWeight &&
    //               package.Weight <= MaxWeight &&
    //               package.Distance >= MinDistance &&
    //               package.Distance <= MaxDistance;
    //    }
    //}
    public sealed class Coupon
    {
        public string Code { get; }
        public decimal DiscountPercentage { get; }

        private readonly List<ICouponRule> _rules = new();

        public Coupon(string code, decimal discountPercentage)
        {
            Code = code;
            DiscountPercentage = discountPercentage;
        }

        public void AddRule(ICouponRule rule)
        {
            _rules.Add(rule);
        }

        public bool IsApplicable(Package package)
        {
            return _rules.All(rule => rule.IsSatisfiedBy(package));
        }
    }

}