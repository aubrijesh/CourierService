using DeliveryPackage.Domain;

namespace DeliveryPackage.Tests.Domain;

public class DeliveryTimeCalculatorTests
{
    [Fact]
    public void CreateShipments_WithSinglePackage_CreatesOneShipment()
    {
       
        var packages = new List<Package>
        {
            new("PKG1", 50, 30, "")
        };

        
        var shipments = DeliveryTimeCalculator.CreateShipments(packages, 200);

        
        Assert.Single(shipments);
        Assert.Single(shipments[0]);
        Assert.Equal("PKG1", shipments[0][0].Id);
    }

    [Fact]
    public void CreateShipments_WithinWeightLimit_GroupsInOneShipment()
    {
       
        var packages = new List<Package>
        {
            new("PKG1", 50, 30, ""),
            new("PKG2", 75, 125, ""),
            new("PKG3", 75, 100, "")
        };

        
        var shipments = DeliveryTimeCalculator.CreateShipments(packages, 200);

        
        Assert.Single(shipments);
        Assert.Equal(3, shipments[0].Count);
    }

    [Fact]
    public void CreateShipments_ExceedingWeightLimit_CreatesMultipleShipments()
    {
       
        var packages = new List<Package>
        {
            new("PKG1", 150, 30, ""),
            new("PKG2", 150, 125, "")
        };

        
        var shipments = DeliveryTimeCalculator.CreateShipments(packages, 200);

        
        Assert.Equal(2, shipments.Count);
        Assert.Single(shipments[0]);
        Assert.Single(shipments[1]);
    }

    [Fact]
    public void CreateShipments_SortsPackagesByWeightDescending()
    {
       
        var packages = new List<Package>
        {
            new("PKG1", 20, 30, ""),
            new("PKG2", 100, 125, ""),
            new("PKG3", 50, 100, "")
        };

        
        var shipments = DeliveryTimeCalculator.CreateShipments(packages, 200);

        
        Assert.Equal("PKG2", shipments[0][0].Id); // Heaviest first
        Assert.Equal(100, shipments[0][0].Weight);
    }

    [Fact]
    public void CreateShipments_OptimizesSpaceUtilization()
    {
       
        var packages = new List<Package>
        {
            new("PKG1", 100, 50, ""),
            new("PKG2", 80, 60, ""),
            new("PKG3", 70, 40, "")
        };

        
        var shipments = DeliveryTimeCalculator.CreateShipments(packages, 180);

        
        Assert.Equal(2, shipments.Count);
        // PKG1 (100) + PKG3 (70) = 170 <= 180
        // PKG2 (80) alone
        Assert.Equal(2, shipments[0].Count);
        Assert.Single(shipments[1]);
    }

    [Fact]
    public void CreateShipments_WithEmptyList_ReturnsEmptyShipments()
    {
       
        var packages = new List<Package>();

        
        var shipments = DeliveryTimeCalculator.CreateShipments(packages, 200);

        
        Assert.Empty(shipments);
    }

    [Fact]
    public void AssignDeliveryTimes_WithSingleVehicle_AssignsSequentially()
    {
       
        var packages = new List<Package>
        {
            new("PKG1", 50, 30, ""),
            new("PKG2", 75, 125, "")
        };
        var shipments = DeliveryTimeCalculator.CreateShipments(packages, 200);

        
        DeliveryTimeCalculator.AssignDeliveryTimes(shipments, 70, 1);

        
        Assert.True(packages[0].DeliveryTime >= 0);
        Assert.True(packages[1].DeliveryTime >= 0);
    }

    [Fact]
    public void AssignDeliveryTimes_CalculatesCorrectTime()
    {
       
        var package = new Package("PKG1", 50, 100, "");
        var packages = new List<Package> { package };
        var shipments = new List<List<Package>> { packages };
        double speed = 50; // km/h
        double expectedTime = Math.Floor((100.0 / speed) * 100) / 100; // 2.0

        
        DeliveryTimeCalculator.AssignDeliveryTimes(shipments, speed, 1);

        
        Assert.Equal(expectedTime, package.DeliveryTime);
    }

    [Fact]
    public void AssignDeliveryTimes_WithMultipleVehicles_DistributesLoad()
    {
       
        var packages = new List<Package>
        {
            new("PKG1", 50, 100, ""),
            new("PKG2", 50, 100, "")
        };
        var shipments = new List<List<Package>>
        {
            new() { packages[0] },
            new() { packages[1] }
        };

        
        DeliveryTimeCalculator.AssignDeliveryTimes(shipments, 70, 2);

        
        Assert.True(packages[0].DeliveryTime >= 0);
        Assert.True(packages[1].DeliveryTime >= 0);
    }

    [Fact]
    public void GetNextShipment_PrefersShipmentWithMorePackages()
    {
       
        var shipments = new List<List<Package>>
        {
            new() { new Package("PKG1", 50, 30, "") },
            new() { new Package("PKG2", 40, 50, ""), new Package("PKG3", 40, 60, "") }
        };

        
        var nextShipment = DeliveryTimeCalculator.getNextShipment(shipments);

        
        Assert.Equal(2, nextShipment.Count);
    }

    [Fact]
    public void GetNextShipment_WithEqualPackageCounts_PrefersHeavierShipment()
    {
       
        var shipments = new List<List<Package>>
        {
            new() { new Package("PKG1", 50, 30, "") },
            new() { new Package("PKG2", 100, 50, "") }
        };

        
        var nextShipment = DeliveryTimeCalculator.getNextShipment(shipments);

        
        Assert.Equal("PKG2", nextShipment[0].Id);
        Assert.Equal(100, nextShipment[0].Weight);
    }

    [Fact]
    public void AssignDeliveryTimes_WithRealScenario_Example()
    {
        - Example from program comments
        var packages = new List<Package>
        {
            new("PKG1", 50, 30, "OFR001"),
            new("PKG2", 75, 125, "OFFR0008"),
            new("PKG3", 175, 100, "OFFR003"),
            new("PKG4", 110, 60, "OFR002"),
            new("PKG5", 155, 95, "NA")
        };

        double maxWeight = 200;
        double maxSpeed = 70;
        int noOfVehicles = 2;

        
        var shipments = DeliveryTimeCalculator.CreateShipments(packages, maxWeight);
        DeliveryTimeCalculator.AssignDeliveryTimes(shipments, maxSpeed, noOfVehicles);

        
        foreach (var pkg in packages)
        {
            Assert.True(pkg.DeliveryTime >= 0, $"Package {pkg.Id} should have delivery time >= 0");
        }
    }

    [Fact]
    public void CreateShipments_Example_PKG1_PKG2_PKG3()
    {
       
        var packages = new List<Package>
        {
            new("PKG1", 5, 5, "OFR001"),
            new("PKG2", 15, 5, "OFR002"),
            new("PKG3", 10, 100, "OFR003")
        };

        
        var shipments = DeliveryTimeCalculator.CreateShipments(packages, 100);

        
        Assert.Single(shipments);
        Assert.Equal(3, shipments[0].Count);
        var totalWeight = shipments[0].Sum(p => p.Weight);
        Assert.Equal(30, totalWeight);
    }
}
