namespace OOP_Session03
{
    public class Shipment
    {
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;

        // Composition: each Shipment owns its exclusive DeliveryAddress value,
        // created with the Shipment and destroyed when the Shipment is destroyed.
        public DeliveryAddress Destination { get; private set; }

        public Shipment(string trackingCode)
        {
            _trackingCode = "TRK-DEFAULT";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);

            TrackingCode = trackingCode;
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            _trackingCode = "TRK-DEFAULT";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = new DeliveryAddress(destination.City, destination.Street, destination.BuildingNumber);

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, string city, string street, int buildingNumber)
            : this(trackingCode, description, weight, deliveryFee, new DeliveryAddress(city, street, buildingNumber))
        {
        }

        public string TrackingCode
        {
            get => _trackingCode;
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value.Trim();
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value.Trim();
            }
        }

        public double Weight
        {
            get => _weight;
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        public virtual decimal EstimatedCost => _deliveryFee + ((decimal)_weight * 5m);

        public void UpdateDeliveryFee(decimal delivery)
        {
            DeliveryFee = delivery;
        }

        // Method Overloading #1: updates the shipment weight directly.
        public void UpdateWeight(double newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        // Method Overloading #2: updates the shipment weight after adding extra packing weight.
        public void UpdateWeight(double newWeight, double extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }

        protected void PrintBaseFields()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Shipment");
            Console.WriteLine();
            PrintBaseFields();
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
