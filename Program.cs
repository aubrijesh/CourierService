// See https://aka.ms/new-console-template for more information

using DeliveryPackage.Domain;

string couponsWithDiscount = string.Join(", ", CouponStore.Coupons.Select(c => $"{c.Code} : {c.DiscountPercentage}%"));
Console.WriteLine($"Utilize these coupon codes for discount [{couponsWithDiscount}]");
Console.WriteLine();
Console.WriteLine("Choose Solution to run");
Console.WriteLine($"1. Problem 1 - Estimate the total delivery cost of each package with an offer code.");
Console.WriteLine($"2. Problem 2 - Calculate the estimated delivery time for every package by maximizing no. of packages in every shipment.");

string choice = Console.ReadLine()!;
if (choice == "1")
{
    Problem.RunProblem1();
}
else if (choice == "2")
{
    Problem.RunProblem2();
}
else
{
    Console.WriteLine("Invalid choice");
}


public class Problem
{
    public static void RunProblem1()
    {
        var (baseCost, packages) = ReadBaseInputAndPackages();
        SolveProblem1(packages, baseCost);
    }

    public static void RunProblem2()
    {
        var (baseCost, packages) = ReadBaseInputAndPackages();

        Console.WriteLine("Enter Max no of Vehicles,Max speed and Max Carriable Weight");
        var firstLine = Console.ReadLine()!.Split();
        int MaxNoVehicles = int.Parse(firstLine[0]);
        int MaxSpeed = int.Parse(firstLine[1]);
        int MaxWeight = int.Parse(firstLine[2]);
        SolveProblem2(packages, baseCost, MaxNoVehicles, MaxSpeed, MaxWeight);

    }
    public static (double baseCost, List<Package> packages) ReadBaseInputAndPackages()
    {

        Console.WriteLine("Enter base delivery cost and no of packages:");

        var firstLine = Console.ReadLine()!.Split();
        int baseCost = int.Parse(firstLine[0]);
        int packageCount = int.Parse(firstLine[1]);

        var packages = new List<Package>();

        Console.WriteLine("Enter package id, weight, distance and offer code");

        // Read package inputs
        for (int i = 0; i < packageCount; i++)
        {
            var parts = Console.ReadLine()!.Split();

            string Id = parts[0].ToString();
            int Weight = int.Parse(parts[1]);
            int Distance = int.Parse(parts[2]);
            string OfferCode = parts[3].ToString();

            Package p = new Package(Id, Weight, Distance, OfferCode);
            packages.Add(p);
        }

        return (baseCost, packages);


    }


    public static void SolveProblem1(List<Package> packages, double baseCost)
    {
        CostCalculator costCalculator = new();

        Console.WriteLine(".............Result............");
        Console.WriteLine("{0,-10} {1,-10} {2,-12}",
            "ID", "Discount", "TotalCost");

        foreach (var pkg in packages)
        {
            Coupon cpn = CouponStore.FindByCode(pkg.OfferCode);
            DeliveryResult rs = costCalculator.Calculate(pkg, cpn, baseCost);

            Console.WriteLine("{0,-10} {1,-10} {2,-12}",
                pkg.Id,
                rs.Discount,
                rs.Cost);
        }
    }

    public static void SolveProblem2(List<Package> packages, double baseDeliveryCost, int noOfVehicles, int maxSpeed, int maxWeight)
    {
        Console.WriteLine("...............Result...............");
        List<List<Package>> shipments = DeliveryTimeCalculator.CreateShipments(packages, maxWeight);
        DeliveryTimeCalculator.AssignDeliveryTimes(shipments, maxSpeed, noOfVehicles);

        // output format: pkg_id1 discount1 total_cost1 estimated_delivery_time1_in_hours
        CostCalculator costCalculator = new();
        foreach (var pkg in packages)
        {
            Coupon cpn = CouponStore.FindByCode(pkg.OfferCode);
            DeliveryResult rs = costCalculator.Calculate(pkg, cpn, baseDeliveryCost);
            Console.WriteLine($"{pkg.Id} {rs.Discount} {rs.Cost} {pkg.DeliveryTime}");
        }
    }
}


