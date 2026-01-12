namespace DeliveryPackage.Domain
{
    public record Package
    {
        public string Id { get; init; }
        public int Weight { get; init; }
        public int Distance { get; init; }
        public string OfferCode { get; init; }
        public double DeliveryTime { get; set; } = 0; // mutable

        public Package(string id, int weight, int distance, string offerCode)
        {
            Id = id;
            Weight = weight;
            Distance = distance;
            OfferCode = offerCode;
        }
    }

}