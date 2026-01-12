using DeliveryPackage.Domain;

namespace DeliveryPackage.Tests.Domain;

public class ConstantsTests
{

    [Fact]
    public void COST_PER_KG_HasCorrectValue()
    {
        Assert.Equal(10.0, Constants.COST_PER_KG);
    }

    [Fact]
    public void COST_PER_KM_HasCorrectValue()
    {
        Assert.Equal(5.0, Constants.COST_PER_KM);
    }

    [Fact]
    public void Constants_ArePublicAndAccessible()
    {
        double costPerKg = Constants.COST_PER_KG;
        double costPerKm = Constants.COST_PER_KM;

=       Assert.True(costPerKg > 0);
        Assert.True(costPerKm > 0);
    }
}
