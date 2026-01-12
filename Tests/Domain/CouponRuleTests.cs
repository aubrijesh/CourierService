using DeliveryPackage.Domain;
using DeliveryPackage.Domain.CouponRule;

namespace DeliveryPackage.Tests.Domain;

public class WeightRuleTests
{
    [Fact]
    public void IsSatisfiedBy_WeightWithinRange_ReturnsTrue()
    {
       
        var rule = new WeightRule(50, 100);
        var package = new Package("PKG1", 75, 100, "");

        
        var result = rule.IsSatisfiedBy(package);

        
        Assert.True(result);
    }

    [Fact]
    public void IsSatisfiedBy_WeightAtMinBoundary_ReturnsTrue()
    {
       
        var rule = new WeightRule(50, 100);
        var package = new Package("PKG1", 50, 100, "");

        
        var result = rule.IsSatisfiedBy(package);

        
        Assert.True(result);
    }

    [Fact]
    public void IsSatisfiedBy_WeightAtMaxBoundary_ReturnsTrue()
    {
       
        var rule = new WeightRule(50, 100);
        var package = new Package("PKG1", 100, 100, "");

        
        var result = rule.IsSatisfiedBy(package);

        
        Assert.True(result);
    }

    [Fact]
    public void IsSatisfiedBy_WeightBelowMin_ReturnsFalse()
    {
       
        var rule = new WeightRule(50, 100);
        var package = new Package("PKG1", 49, 100, "");

        
        var result = rule.IsSatisfiedBy(package);

        
        Assert.False(result);
    }

    [Fact]
    public void IsSatisfiedBy_WeightAboveMax_ReturnsFalse()
    {
       
        var rule = new WeightRule(50, 100);
        var package = new Package("PKG1", 101, 100, "");

        
        var result = rule.IsSatisfiedBy(package);

        
        Assert.False(result);
    }

    [Fact]
    public void Constructor_InitializesMinAndMax()
    {
        
        var rule = new WeightRule(10, 50);

        
        Assert.Equal(10, rule.Min);
        Assert.Equal(50, rule.Max);
    }

    [Fact]
    public void IsSatisfiedBy_WithZeroWeight_WorksCorrectly()
    {
       
        var rule = new WeightRule(0, 100);
        var package = new Package("PKG1", 0, 100, "");

        
        var result = rule.IsSatisfiedBy(package);

        
        Assert.True(result);
    }
}

public class DistanceRuleTests
{
    [Fact]
    public void IsSatisfiedBy_DistanceWithinRange_ReturnsTrue()
    {
       
        var rule = new DistanceRule(10, 200);
        var package = new Package("PKG1", 50, 100, "");

        
        var result = rule.IsSatisfiedBy(package);

        
        Assert.True(result);
    }

    [Fact]
    public void IsSatisfiedBy_DistanceAtMinBoundary_ReturnsTrue()
    {
       
        var rule = new DistanceRule(10, 200);
        var package = new Package("PKG1", 50, 10, "");

        
        var result = rule.IsSatisfiedBy(package);

        
        Assert.True(result);
    }

    [Fact]
    public void IsSatisfiedBy_DistanceAtMaxBoundary_ReturnsTrue()
    {
       
        var rule = new DistanceRule(10, 200);
        var package = new Package("PKG1", 50, 200, "");

        
        var result = rule.IsSatisfiedBy(package);

        
        Assert.True(result);
    }

    [Fact]
    public void IsSatisfiedBy_DistanceBelowMin_ReturnsFalse()
    {
       
        var rule = new DistanceRule(10, 200);
        var package = new Package("PKG1", 50, 9, "");

        
        var result = rule.IsSatisfiedBy(package);

        
        Assert.False(result);
    }

    [Fact]
    public void IsSatisfiedBy_DistanceAboveMax_ReturnsFalse()
    {
       
        var rule = new DistanceRule(10, 200);
        var package = new Package("PKG1", 50, 201, "");

        
        var result = rule.IsSatisfiedBy(package);

        
        Assert.False(result);
    }

    [Fact]
    public void Constructor_InitializesMinAndMax()
    {
        
        var rule = new DistanceRule(5, 150);

        
        Assert.Equal(5, rule.Min);
        Assert.Equal(150, rule.Max);
    }

    [Fact]
    public void IsSatisfiedBy_WithZeroDistance_WorksCorrectly()
    {
       
        var rule = new DistanceRule(0, 100);
        var package = new Package("PKG1", 50, 0, "");

        
        var result = rule.IsSatisfiedBy(package);

        
        Assert.True(result);
    }
}
