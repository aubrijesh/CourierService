using DeliveryPackage.Domain;

namespace DeliveryPackage.Tests.Domain;

public class CouponStoreTests
{
    [Fact]
    public void FindByCode_WithValidCode_ReturnsCoupon()
    {
        
        var coupon = CouponStore.FindByCode("OFR001");

       
        Assert.NotNull(coupon);
        Assert.Equal("OFR001", coupon.Code);
        Assert.Equal(10, coupon.DiscountPercentage);
    }

    [Fact]
    public void FindByCode_WithInvalidCode_ReturnsNull()
    {
        
        var coupon = CouponStore.FindByCode("INVALID");

       
        Assert.Null(coupon);
    }

    [Theory]
    [InlineData("OFR001", 10)]
    [InlineData("OFR002", 7)]
    [InlineData("OFR003", 5)]
    public void FindByCode_ReturnsCorrectDiscountPercentage(string code, decimal expectedDiscount)
    {
        
        var coupon = CouponStore.FindByCode(code);

       
        Assert.NotNull(coupon);
        Assert.Equal(expectedDiscount, coupon.DiscountPercentage);
    }

    [Fact]
    public void Coupons_ContainsAllPredefinedCoupons()
    {
       
        Assert.Contains(CouponStore.Coupons, c => c.Code == "OFR001");
        Assert.Contains(CouponStore.Coupons, c => c.Code == "OFR002");
        Assert.Contains(CouponStore.Coupons, c => c.Code == "OFR003");
        Assert.Equal(3, CouponStore.Coupons.Count);
    }

    [Fact]
    public void OFR001_HasCorrectRules()
    {
       
        var coupon = CouponStore.FindByCode("OFR001");
        Assert.NotNull(coupon);
        var validPackage = new Package("PKG1", 100, 100, "OFR001");
        var invalidPackageWeight = new Package("PKG2", 50, 100, "OFR001"); // Weight < 70
        var invalidPackageDistance = new Package("PKG3", 100, 250, "OFR001"); // Distance > 200

         & Assert
        Assert.True(coupon.IsApplicable(validPackage));
        Assert.False(coupon.IsApplicable(invalidPackageWeight));
        Assert.False(coupon.IsApplicable(invalidPackageDistance));
    }

    [Fact]
    public void OFR002_HasCorrectRules()
    {
       
        var coupon = CouponStore.FindByCode("OFR002");
        Assert.NotNull(coupon);
        var validPackage = new Package("PKG1", 150, 100, "OFR002");
        var invalidPackageWeight = new Package("PKG2", 50, 100, "OFR002"); // Weight < 100
        var invalidPackageDistance = new Package("PKG3", 150, 30, "OFR002"); // Distance < 50

         & Assert
        Assert.True(coupon.IsApplicable(validPackage));
        Assert.False(coupon.IsApplicable(invalidPackageWeight));
        Assert.False(coupon.IsApplicable(invalidPackageDistance));
    }

    [Fact]
    public void OFR003_HasCorrectRules()
    {
       
        var coupon = CouponStore.FindByCode("OFR003");
        Assert.NotNull(coupon);
        var validPackage = new Package("PKG1", 50, 100, "OFR003");
        var invalidPackageWeight = new Package("PKG2", 200, 100, "OFR003"); // Weight > 150
        var invalidPackageDistance = new Package("PKG3", 50, 30, "OFR003"); // Distance < 50

         & Assert
        Assert.True(coupon.IsApplicable(validPackage));
        Assert.False(coupon.IsApplicable(invalidPackageWeight));
        Assert.False(coupon.IsApplicable(invalidPackageDistance));
    }

    [Fact]
    public void FindByCode_IsCaseSensitive()
    {
        
        var coupon = CouponStore.FindByCode("ofr001"); // lowercase

       
        Assert.Null(coupon);
    }

    [Fact]
    public void OFR001_BoundaryConditions_MinWeight()
    {
       
        var coupon = CouponStore.FindByCode("OFR001");
        Assert.NotNull(coupon);
        var packageAtMin = new Package("PKG1", 70, 100, "OFR001");
        var packageBelowMin = new Package("PKG2", 69, 100, "OFR001");

         & Assert
        Assert.True(coupon.IsApplicable(packageAtMin));
        Assert.False(coupon.IsApplicable(packageBelowMin));
    }

    [Fact]
    public void OFR001_BoundaryConditions_MaxWeight()
    {
       
        var coupon = CouponStore.FindByCode("OFR001");
        Assert.NotNull(coupon);
        var packageAtMax = new Package("PKG1", 200, 100, "OFR001");
        var packageAboveMax = new Package("PKG2", 201, 100, "OFR001");

         & Assert
        Assert.True(coupon.IsApplicable(packageAtMax));
        Assert.False(coupon.IsApplicable(packageAboveMax));
    }
}
