namespace OOP_Session03
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public StandardShipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            string city,
            string street,
            int buildingNumber)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            PrintBaseFields();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
