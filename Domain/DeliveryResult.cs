namespace DeliveryPackage.Domain
{
    public class DeliveryResult
    {
        public string Id { get; set; }
        public double Cost { get; set; }
        public double Discount { get; set; }

        public DeliveryResult() { }
        public DeliveryResult(string id, double cost, double discount)
        { 
            this.Id = id;
            this.Cost = cost;
            this.Discount = discount;
        }

        public override string ToString()
        {
            return $"{Id} {Discount} {Cost} ";
        }
    }
}