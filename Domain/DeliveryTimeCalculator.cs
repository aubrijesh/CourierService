using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryPackage.Domain
{
    internal class DeliveryTimeCalculator
    {
        private static double Round2(double value)
        {
            return Math.Floor(value * 100) / 100;
        }
    
        public static List<List<Package>> CreateShipments(List<Package> packages, double maxWeight)
        {
            var shipments = new List<List<Package>>();

            var sortedPackages = packages
                .OrderByDescending(p => p.Weight)
                .ToList();

            foreach (var pkg in sortedPackages)
            {
                List<Package>? bestShipment = null;
                double smallestRemainingSpace = double.MaxValue;

                // Try to fit package into the "best" existing shipment
                foreach (var shipment in shipments)
                {
                    double shipmentWeight = shipment.Sum(p => p.Weight);
                    double remainingSpace = maxWeight - shipmentWeight;

                    if (pkg.Weight <= remainingSpace &&
                        remainingSpace - pkg.Weight < smallestRemainingSpace)
                    {
                        bestShipment = shipment;
                        smallestRemainingSpace = remainingSpace - pkg.Weight;
                    }
                }

                if (bestShipment == null)
                {
                    bestShipment = new List<Package>();
                    shipments.Add(bestShipment);
                }

                bestShipment.Add(pkg);
            }

            // Optional: order shipments by filled weight DESC (nearest to max first)
            //shipments = shipments
            //    .OrderByDescending(s => s.Sum(p => p.Weight))
            //    .ToList();

            return shipments;
        }


        public static List<Package> GetNextShipment(List<List<Package>> shipments)
        {
            // 1- Max of no of package in shipment
            // 2- Haviour shipment if same no of package
            // 3- if weight is also same then prefernece should be given to shipment which be shipped earliest (less distance)

            Dictionary<int, int> maxpackageCountIndex = new();
            Dictionary<int, int> maxWeightIndex = new();

            int index = 0;
            int maxPackageCountIndex = 0;
            int maxShipmentWeightIndex = 0;
            int maxpackageCount = 0;
            int maxShipmentWeight = 0;
            foreach (var shipment in shipments)
            {
                int packageCount = shipment.Count;
                int weight = shipment.Sum(p => p.Weight);
                if (packageCount > maxpackageCount)
                {
                    maxpackageCount = packageCount;
                    maxPackageCountIndex = index;
                }

                if (weight > maxShipmentWeight)
                {
                    maxShipmentWeight = weight;
                    maxShipmentWeightIndex = index;
                }

                index++;
            }

            if (maxpackageCount > 1)
            {
                return shipments.ElementAt(maxPackageCountIndex);
            }
            else if (maxShipmentWeight > 0)
            {
                return shipments[maxShipmentWeightIndex];
            }
            return null;
        }

        public static void AssignDeliveryTimes(List<List<Package>> shipments, double speed, int noOfVehicles)
        {
            List<Dictionary<string, double>> vehicalList = new();

            for (int i = 0; i < noOfVehicles; i++)
            {
                vehicalList.Add(new Dictionary<string, double>()
                {
                    { "AvailableAt", 0 }
                });
            }


            while (shipments.Count > 0)
            {
                List<Package> shipment = GetNextShipment(shipments);
                shipments.Remove(shipment);
                var vehicle = vehicalList.OrderBy(v => v["AvailableAt"]).First();

                double maxPkgDistance = 0;
                foreach (var pkg in shipment)
                {
                    maxPkgDistance = maxPkgDistance < pkg.Distance ? pkg.Distance : maxPkgDistance;
                    pkg.DeliveryTime =
                       Round2(vehicle["AvailableAt"] + (pkg.Distance / speed));
                }

                double travelTime = Round2(maxPkgDistance / speed);

                double totalTime = shipments.Count > 0
                    ? Round2(travelTime * 2)
                    : travelTime;

                vehicle["AvailableAt"] =
                    Round2(vehicle["AvailableAt"] + totalTime);
            }
        }
    }
}

