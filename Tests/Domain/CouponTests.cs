using DeliveryPackage.Domain;
using DeliveryPackage.Domain.CouponRule;

namespace DeliveryPackage.Tests.Domain;

public class CouponTests
{
    [Fact]
    public void IsApplicable_WhenAllRulesSatisfied_ReturnsTrue()
    {
        
        var coupon = new Coupon("TEST001", 10);
        coupon.AddRule(new WeightRule(50, 100));
        coupon.AddRule(new DistanceRule(10, 200));
        var package = new Package("PKG1", 75, 50, "TEST001");

        
        var result = coupon.IsApplicable(package);

        
        Assert.True(result);
    }

    [Fact]
    public void IsApplicable_WhenWeightRuleFails_ReturnsFalse()
    {
        
        var coupon = new Coupon("TEST002", 15);
        coupon.AddRule(new WeightRule(50, 100));
        coupon.AddRule(new DistanceRule(10, 200));
        var package = new Package("PKG2", 150, 50, "TEST002"); // Weight exceeds max

        
        var result = coupon.IsApplicable(package);

        
        Assert.False(result);
    }

    [Fact]
    public void IsApplicable_WhenDistanceRuleFails_ReturnsFalse()
    {
        
        var coupon = new Coupon("TEST003", 20);
        coupon.AddRule(new WeightRule(50, 100));
        coupon.AddRule(new DistanceRule(10, 200));
        var package = new Package("PKG3", 75, 250, "TEST003"); // Distance exceeds max

        
        var result = coupon.IsApplicable(package);

        
        Assert.False(result);
    }

    [Fact]
    public void IsApplicable_WithNoRules_ReturnsTrue()
    {
        
        var coupon = new Coupon("TEST004", 5);
        var package = new Package("PKG4", 1000, 1000, "TEST004");

        
        var result = coupon.IsApplicable(package);

        
        Assert.True(result);
    }

    [Fact]
    public void AddRule_AddsMultipleRules_AllMustBeSatisfied()
    {
        
        var coupon = new Coupon("TEST005", 25);
        coupon.AddRule(new WeightRule(10, 50));
        coupon.AddRule(new DistanceRule(5, 100));
        var validPackage = new Package("PKG5", 30, 50, "TEST005");
        var invalidPackage = new Package("PKG6", 30, 150, "TEST005");

         & Assert
        Assert.True(coupon.IsApplicable(validPackage));
        Assert.False(coupon.IsApplicable(invalidPackage));
    }

    [Fact]
    public void Constructor_InitializesProperties()
    {
         & Act
        var coupon = new Coupon("CODE123", 15);

        
        Assert.Equal("CODE123", coupon.Code);
        Assert.Equal(15, coupon.DiscountPercentage);
    }

    [Fact]
    public void IsApplicable_WithMultipleRulesAllSatisfied_ReturnsTrue()
    {
        
        var coupon = new Coupon("TEST006", 10);
        coupon.AddRule(new WeightRule(20, 100));
        coupon.AddRule(new DistanceRule(50, 300));
        coupon.AddRule(new WeightRule(40, 80)); // More restrictive
        var package = new Package("PKG7", 60, 150, "TEST006");

        
        var result = coupon.IsApplicable(package);

        
        Assert.True(result);
    }
}
