namespace OOP_Session03
{
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        public ExpressShipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _extraFee = 0m;
            ExtraFee = extraFee;
        }

        public ExpressShipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            string city,
            string street,
            int buildingNumber,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
            _extraFee = 0m;
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5m) + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            PrintBaseFields();
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
