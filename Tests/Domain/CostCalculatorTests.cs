using DeliveryPackage.Domain;
using DeliveryPackage.Domain.CouponRule;

namespace DeliveryPackage.Tests.Domain;

public class CostCalculatorTests
{
    private readonly CostCalculator _calculator;

    public CostCalculatorTests()
    {
        _calculator = new CostCalculator();
    }

    [Fact]
    public void Calculate_WithoutCoupon_ReturnsCorrectCost()
    {
        
        var package = new Package("PKG1", 10, 100, "");
        double expectedCost = (10 * Constants.COST_PER_KG) + (100 * Constants.COST_PER_KM); // 10*10 + 100*5 = 600

        
        var result = _calculator.Calculate(package);

        
        Assert.Equal("PKG1", result.Id);
        Assert.Equal(expectedCost, result.Cost);
        Assert.Equal(0, result.Discount);
    }

    [Fact]
    public void Calculate_WithValidCoupon_AppliesDiscount()
    {
        
        var package = new Package("PKG2", 100, 100, "OFR001");
        var coupon = CouponStore.FindByCode("OFR001");
        double deliveryCost = (100 * Constants.COST_PER_KG) + (100 * Constants.COST_PER_KM); // 1500
        double expectedDiscount = deliveryCost * 0.10; // 150
        double expectedCost = deliveryCost - expectedDiscount; // 1350

        
        var result = _calculator.Calculate(package, coupon);

        
        Assert.Equal("PKG2", result.Id);
        Assert.Equal(expectedDiscount, result.Discount);
        Assert.Equal(expectedCost, result.Cost);
    }

    [Fact]
    public void Calculate_WithInvalidCouponCode_NoDiscount()
    {
        
        var package = new Package("PKG3", 50, 50, "INVALID");
        var coupon = new Coupon("INVALID", 20);
        double expectedCost = (50 * Constants.COST_PER_KG) + (50 * Constants.COST_PER_KM); // 750

        
        var result = _calculator.Calculate(package, coupon);

        
        Assert.Equal("PKG3", result.Id);
        Assert.Equal(expectedCost, result.Cost);
        Assert.Equal(0, result.Discount);
    }

    [Fact]
    public void Calculate_WithCouponNotMatchingCriteria_NoDiscount()
    {
         - OFR001 requires weight 70-200, distance 0-200
        var package = new Package("PKG4", 50, 100, "OFR001"); // Weight 50 < 70
        var coupon = CouponStore.FindByCode("OFR001");
        double expectedCost = (50 * Constants.COST_PER_KG) + (100 * Constants.COST_PER_KM); // 1000

        
        var result = _calculator.Calculate(package, coupon);

        
        Assert.Equal("PKG4", result.Id);
        Assert.Equal(expectedCost, result.Cost);
        Assert.Equal(0, result.Discount);
    }

    [Fact]
    public void Calculate_WithBaseDeliveryCost_IncludesInTotal()
    {
        
        var package = new Package("PKG5", 10, 10, "");
        double baseDeliveryCost = 100;
        double expectedCost = baseDeliveryCost + (10 * Constants.COST_PER_KG) + (10 * Constants.COST_PER_KM); // 100 + 100 + 50 = 250

        
        var result = _calculator.Calculate(package, null, baseDeliveryCost);

        
        Assert.Equal(expectedCost, result.Cost);
    }

    [Fact]
    public void Calculate_WithZeroWeightAndDistance_ReturnsOnlyBaseCost()
    {
        
        var package = new Package("PKG6", 0, 0, "");
        double baseDeliveryCost = 50;

        
        var result = _calculator.Calculate(package, null, baseDeliveryCost);

        
        Assert.Equal(baseDeliveryCost, result.Cost);
    }

    [Fact]
    public void Calculate_WithOFR002_AppliesCorrectDiscount()
    {
        
        var package = new Package("PKG7", 150, 100, "OFR002");
        var coupon = CouponStore.FindByCode("OFR002");
        double deliveryCost = (150 * Constants.COST_PER_KG) + (100 * Constants.COST_PER_KM); // 2000
        double expectedDiscount = deliveryCost * 0.07; // 140
        double expectedCost = deliveryCost - expectedDiscount; // 1860

        
        var result = _calculator.Calculate(package, coupon);

        
        Assert.Equal(expectedDiscount, result.Discount);
        Assert.Equal(expectedCost, result.Cost);
    }

    [Fact]
    public void Calculate_WithOFR003_AppliesCorrectDiscount()
    {
        
        var package = new Package("PKG8", 50, 100, "OFR003");
        var coupon = CouponStore.FindByCode("OFR003");
        double deliveryCost = (50 * Constants.COST_PER_KG) + (100 * Constants.COST_PER_KM); // 1000
        double expectedDiscount = deliveryCost * 0.05; // 50
        double expectedCost = deliveryCost - expectedDiscount; // 950

        
        var result = _calculator.Calculate(package, coupon);

        
        Assert.Equal(expectedDiscount, result.Discount);
        Assert.Equal(expectedCost, result.Cost);
    }
}
