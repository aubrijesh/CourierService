using DeliveryPackage.Domain;
using DeliveryPackage.Services;

namespace DeliveryPackage.Tests.Integration;

public class EndToEndTests
{
    [Fact]
    public void FullDeliveryFlow_WithCouponAndDeliveryTime_WorksCorrectly()
    {
        // Arrange
        var packages = new List<Package>
        {
            new("PKG1", 50, 30, "OFR001"),
            new("PKG2", 75, 125, "OFFR0008"),
            new("PKG3", 175, 100, "OFFR003"),
            new("PKG4", 110, 60, "OFR002"),
            new("PKG5", 155, 95, "NA")
        };

        double maxSpeed = 70;
        double maxWeight = 200;
        int noOfVehicles = 2;
        double baseCost = 100;

        var deliveryService = new DeliveryService();
        var costCalculator = new CostCalculator();

        // Act - Calculate delivery times
        var shipments = DeliveryTimeCalculator.CreateShipments(packages, maxWeight);
        DeliveryTimeCalculator.AssignDeliveryTimes(shipments, maxSpeed, noOfVehicles);

        // Act - Calculate costs
        var results = new List<(Package package, DeliveryResult result)>();
        foreach (var pkg in packages)
        {
            var coupon = CouponStore.FindByCode(pkg.OfferCode);
            var result = costCalculator.Calculate(pkg, coupon, baseCost);
            results.Add((pkg, result));
        }

        // Assert
        Assert.Equal(5, results.Count);
        foreach (var (pkg, result) in results)
        {
            Assert.Equal(pkg.Id, result.Id);
            Assert.True(result.Cost > 0, $"Package {pkg.Id} should have cost > 0");
            Assert.True(pkg.DeliveryTime >= 0, $"Package {pkg.Id} should have delivery time >= 0");
        }
    }

    [Fact]
    public void Example_ThreePackages_WithBaseCost100()
    {
        // Arrange - Example from Program.cs
        var packages = new List<Package>
        {
            new("PKG1", 5, 5, "OFR001"),
            new("PKG2", 15, 5, "OFR002"),
            new("PKG3", 10, 100, "OFR003")
        };

        double baseCost = 100;
        var costCalculator = new CostCalculator();

        // Act
        var results = new List<DeliveryResult>();
        foreach (var pkg in packages)
        {
            var coupon = CouponStore.FindByCode(pkg.OfferCode);
            results.Add(costCalculator.Calculate(pkg, coupon, baseCost));
        }

        // Assert
        Assert.Equal(3, results.Count);
        
        // PKG1: 5kg, 5km, no discount (doesn't meet OFR001 criteria)
        // Cost = 100 + 5*10 + 5*5 = 175
        Assert.Equal("PKG1", results[0].Id);
        Assert.Equal(0, results[0].Discount);
        Assert.Equal(175, results[0].Cost);

        // PKG2: 15kg, 5km, no discount (doesn't meet OFR002 criteria)
        // Cost = 100 + 15*10 + 5*5 = 275
        Assert.Equal("PKG2", results[1].Id);
        Assert.Equal(0, results[1].Discount);
        Assert.Equal(275, results[1].Cost);

        // PKG3: 10kg, 100km, meets OFR003 (10-150kg, 50-250km)
        // Cost = 100 + 10*10 + 100*5 = 700, Discount = 5% = 35
        Assert.Equal("PKG3", results[2].Id);
        Assert.Equal(35, results[2].Discount);
        Assert.Equal(665, results[2].Cost);
    }

    [Fact]
    public void ShipmentOptimization_MultiplePackages_DistributesEfficiently()
    {
        // Arrange
        var packages = new List<Package>
        {
            new("PKG1", 100, 50, ""),
            new("PKG2", 80, 60, ""),
            new("PKG3", 70, 40, ""),
            new("PKG4", 50, 30, "")
        };

        double maxWeight = 180;

        // Act
        var shipments = DeliveryTimeCalculator.CreateShipments(packages, maxWeight);

        // Assert
        Assert.True(shipments.Count >= 2, "Should create at least 2 shipments");
        foreach (var shipment in shipments)
        {
            var totalWeight = shipment.Sum(p => p.Weight);
            Assert.True(totalWeight <= maxWeight, $"Shipment weight {totalWeight} should not exceed {maxWeight}");
        }
    }

    [Fact]
    public void AllCoupons_ApplyCorrectly_ToEligiblePackages()
    {
        // Arrange
        var testCases = new[]
        {
            (package: new Package("PKG1", 100, 100, "OFR001"), couponCode: "OFR001", shouldApply: true),   // 70-200kg, 0-200km
            (package: new Package("PKG2", 50, 100, "OFR001"), couponCode: "OFR001", shouldApply: false),   // Below min weight
            (package: new Package("PKG3", 150, 100, "OFR002"), couponCode: "OFR002", shouldApply: true),   // 100-250kg, 50-150km
            (package: new Package("PKG4", 150, 30, "OFR002"), couponCode: "OFR002", shouldApply: false),   // Below min distance
            (package: new Package("PKG5", 50, 100, "OFR003"), couponCode: "OFR003", shouldApply: true),    // 10-150kg, 50-250km
            (package: new Package("PKG6", 200, 100, "OFR003"), couponCode: "OFR003", shouldApply: false)   // Above max weight
        };

        var costCalculator = new CostCalculator();

        // Act & Assert
        foreach (var testCase in testCases)
        {
            var coupon = CouponStore.FindByCode(testCase.couponCode);
            var result = costCalculator.Calculate(testCase.package, coupon);

            if (testCase.shouldApply)
            {
                Assert.True(result.Discount > 0, 
                    $"Package {testCase.package.Id} should have discount applied for {testCase.couponCode}");
            }
            else
            {
                Assert.True(result.Discount == 0, 
                    $"Package {testCase.package.Id} should NOT have discount applied for {testCase.couponCode}");
            }
        }
    }
}
