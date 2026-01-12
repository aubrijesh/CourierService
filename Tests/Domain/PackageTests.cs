using DeliveryPackage.Domain;

namespace DeliveryPackage.Tests.Domain;

public class PackageTests
{
    [Fact]
    public void Constructor_InitializesAllProperties()
    {
        
        var package = new Package("PKG1", 50, 100, "OFR001");

        
        Assert.Equal("PKG1", package.Id);
        Assert.Equal(50, package.Weight);
        Assert.Equal(100, package.Distance);
        Assert.Equal("OFR001", package.OfferCode);
        Assert.Equal(0, package.DeliveryTime);
    }

    [Fact]
    public void DeliveryTime_IsMutable_CanBeSet()
    {
        
        var package = new Package("PKG1", 50, 100, "OFR001");

        
        package.DeliveryTime = 3.5;

        
        Assert.Equal(3.5, package.DeliveryTime);
    }

    [Fact]
    public void Package_WithInit_CreatesCorrectly()
    {
        
        var package = new Package("PKG2", 75, 125, "");

        
        Assert.Equal("PKG2", package.Id);
        Assert.Equal(75, package.Weight);
        Assert.Equal(125, package.Distance);
        Assert.Equal("", package.OfferCode);
    }

    [Fact]
    public void Package_WithZeroValues_CreatesSuccessfully()
    {
        
        var package = new Package("PKG0", 0, 0, "");

        
        Assert.Equal("PKG0", package.Id);
        Assert.Equal(0, package.Weight);
        Assert.Equal(0, package.Distance);
    }

    [Fact]
    public void Package_RecordType_SupportsEquality()
    {
        
        var package1 = new Package("PKG1", 50, 100, "OFR001");
        var package2 = new Package("PKG1", 50, 100, "OFR001");
        var package3 = new Package("PKG2", 50, 100, "OFR001");

         & Assert
        Assert.Equal(package1, package2); // Same values
        Assert.NotEqual(package1, package3); // Different Id
    }

    [Fact]
    public void DeliveryTime_DefaultValue_IsZero()
    {
         & Act
        var package = new Package("PKG1", 50, 100, "OFR001");

        
        Assert.Equal(0, package.DeliveryTime);
    }
}
