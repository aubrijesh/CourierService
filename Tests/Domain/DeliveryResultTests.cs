using DeliveryPackage.Domain;

namespace DeliveryPackage.Tests.Domain;

public class DeliveryResultTests
{
    [Fact]
    public void DefaultConstructor_InitializesEmptyObject()
    {
        
        var result = new DeliveryResult();

        
        Assert.Null(result.Id);
        Assert.Equal(0, result.Cost);
        Assert.Equal(0, result.Discount);
    }

    [Fact]
    public void ParameterizedConstructor_InitializesAllProperties()
    {
        
        var result = new DeliveryResult("PKG1", 500.0, 50.0);

        
        Assert.Equal("PKG1", result.Id);
        Assert.Equal(500.0, result.Cost);
        Assert.Equal(50.0, result.Discount);
    }

    [Fact]
    public void Properties_AreSettable()
    {
        
        var result = new DeliveryResult();

        
        result.Id = "PKG2";
        result.Cost = 750.0;
        result.Discount = 75.0;

        
        Assert.Equal("PKG2", result.Id);
        Assert.Equal(750.0, result.Cost);
        Assert.Equal(75.0, result.Discount);
    }

    [Fact]
    public void ToString_ReturnsFormattedString()
    {
        
        var result = new DeliveryResult("PKG1", 500.0, 50.0);

        
        var output = result.ToString();

        
        Assert.Equal("PKG1 50 500 ", output);
    }

    [Fact]
    public void ToString_WithZeroValues_ReturnsCorrectFormat()
    {
        
        var result = new DeliveryResult("PKG0", 0, 0);

        
        var output = result.ToString();

        
        Assert.Equal("PKG0 0 0 ", output);
    }

    [Fact]
    public void DeliveryResult_WithDecimalValues_HandlesCorrectly()
    {
         & Act
        var result = new DeliveryResult("PKG3", 1350.75, 150.25);

        
        Assert.Equal("PKG3", result.Id);
        Assert.Equal(1350.75, result.Cost);
        Assert.Equal(150.25, result.Discount);
    }
}
