# Courier Service - Delivery Package Cost & Time Calculator

A .NET 8 console application that calculates delivery costs with discount coupons and estimates delivery times for packages using optimal vehicle routing.

## Overview

This application solves two main problems:
1. **Problem 1**: Calculate the total delivery cost of each package with applicable offer codes
2. **Problem 2**: Calculate estimated delivery time for packages by optimizing vehicle shipments

## Features

- ✅ Cost calculation with base delivery charges
- ✅ Coupon-based discount system with validation rules (weight and distance)
- ✅ Delivery time estimation with vehicle routing optimization
- ✅ Maximum package optimization per shipment
- ✅ Comprehensive unit and integration tests

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- Visual Studio 2022 or VS Code (optional)
- Git (for cloning the repository)

## Getting Started

### Clone the Repository

```bash
git clone https://github.com/aubrijesh/CourierService.git
cd CourierService
```

### Build the Project

```bash
dotnet build
```

### Run the Application

```bash
dotnet run
```

Or with the project file:

```bash
dotnet run --project DeliveryPackage.csproj
```

## Usage

### Problem 1: Cost Calculation with Coupons

**Input Format:**
```
<base_delivery_cost> <no_of_packages>
<pkg_id1> <pkg_weight1_kg> <distance1_km> <offer_code1>
<pkg_id2> <pkg_weight2_kg> <distance2_km> <offer_code2>
...
```

**Example:**
```
100 3
PKG1 5 5 OFR001
PKG2 15 5 OFR002
PKG3 10 100 OFR003
```

**Output:**
```
ID         Discount   TotalCost
PKG1       0          175
PKG2       0          275
PKG3       35         665
```

### Problem 2: Delivery Time Estimation

**Input Format:**
```
<base_delivery_cost> <no_of_packages>
<pkg_id1> <pkg_weight1_kg> <distance1_km> <offer_code1>
<pkg_id2> <pkg_weight2_kg> <distance2_km> <offer_code2>
...
<no_of_vehicles> <max_speed_km/hr> <max_carriable_weight_kg>
```

**Example:**
```
100 5
PKG1 50 30 OFR001
PKG2 75 125 OFR002
PKG3 175 100 OFR003
PKG4 110 60 OFR002
PKG5 155 95 NA
2 70 200
```

**Output:**
```
PKG1 0 750 3.98
PKG2 0 1475 1.78
PKG3 0 2350 1.42
PKG4 105 1395 0.85
PKG5 0 2125 4.19
```

## Available Coupons

| Coupon Code | Discount | Weight Range (kg) | Distance Range (km) |
|-------------|----------|-------------------|---------------------|
| OFR001      | 10%      | 70 - 200          | 0 - 200             |
| OFR002      | 7%       | 100 - 250         | 50 - 150            |
| OFR003      | 5%       | 10 - 150          | 50 - 250            |

*Note: Coupons are only applied if BOTH weight and distance criteria are met.*

## Project Structure

```
DeliveryPackage/
├── Domain/
│   ├── Coupon.cs                    # Coupon model with validation rules
│   ├── CouponStore.cs               # Predefined coupon repository
│   ├── Package.cs                   # Package model
│   ├── DeliveryResult.cs            # Result model for cost calculation
│   ├── CostCalculator.cs            # Cost calculation logic
│   ├── DeliveryTimeCalculator.cs    # Delivery time optimization
│   ├── Constants.cs                 # Application constants
│   └── CouponRule/
│       ├── ICouponRule.cs           # Coupon rule interface
│       ├── WeightRule.cs            # Weight validation rule
│       └── DistanceRule.cs          # Distance validation rule
├── Tests/
│   ├── Domain/                      # Unit tests for domain logic
│   └── Integration/                 # End-to-end integration tests
├── Program.cs                       # Application entry point
└── DeliveryPackage.csproj           # Project file
```

## Running Tests

### Run All Tests

```bash
cd Tests
dotnet test
```

### Run Tests with Detailed Output

```bash
dotnet test --verbosity normal
```

### Run Tests with Coverage

```bash
dotnet test --collect:"XPlat Code Coverage"
```

## Algorithm Details

### Cost Calculation
```
Total Cost = Base Cost + (Package Weight × 10) + (Distance × 5) - Discount
Discount = Total Cost × (Coupon Discount %) [if coupon rules are satisfied]
```

### Delivery Time Optimization
- Groups packages into shipments to maximize weight capacity
- Prioritizes heavier packages first
- Calculates delivery time based on distance and vehicle speed
- Accounts for vehicle return trips
- Formula: `Delivery Time = Distance / Speed (in hours)`

## Development

### Adding New Coupons

Modify `Domain/CouponStore.cs`:

```csharp
Coupon c4 = new Coupon("OFR004", 15);
c4.AddRule(new WeightRule(50, 100));
c4.AddRule(new DistanceRule(10, 50));
Coupons.Add(c4);
```

### Adding Custom Rules

Implement the `ICouponRule` interface:

```csharp
public class CustomRule : ICouponRule
{
    public bool Validate(Package package)
    {
        // Your validation logic
    }
}
```

## Technologies Used

- **.NET 8.0** - Framework
- **C# 12** - Programming Language
- **xUnit** - Testing Framework
- **Console Application** - User Interface

## Troubleshooting

### Build Errors

If you encounter build errors:
```bash
dotnet clean
dotnet restore
dotnet build
```

### Test Failures

Ensure you're using .NET 8 SDK:
```bash
dotnet --version
```