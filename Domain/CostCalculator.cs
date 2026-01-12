

namespace DeliveryPackage.Domain
{
    public class CostCalculator
    {

        public DeliveryResult Calculate(Package package, Coupon? coupon = null, double baseDeliveryCost=0)
        {
            DeliveryResult pac = new();

            double deliverCost = baseDeliveryCost + (package.Weight * Constants.COST_PER_KG) + (package.Distance * Constants.COST_PER_KM);
            double discount = 0;
            // Check if coupon is valid and applicable
            if (coupon?.Code != null && CouponStore.FindByCode(coupon.Code) is not null)
            {
                
                if (coupon.IsApplicable(package))
                {
                    // Apply discount logic here
                    discount = (deliverCost * (double)coupon.DiscountPercentage) / 100;

                }
               
                pac.Id = package.Id;
                pac.Discount = discount;
                pac.Cost = deliverCost - discount;
            }
            // No coupon code or not found
            else
            {
                pac.Id = package.Id;
                pac.Discount = discount;
                pac.Cost = deliverCost;
            }
            return pac;
        }

    }
}