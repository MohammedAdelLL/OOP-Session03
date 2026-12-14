namespace OOP_Session03
{
    public class DeliveryCenter
    {
        private readonly Shipment?[] _shipments;
        private int _count;

        public string CenterName { get; set; }

        // Aggregation: Driver can exist independently of DeliveryCenter.
        public Driver? Driver { get; set; }

        public DeliveryCenter(string centerName = "Main Delivery Center", Driver? driver = null)
        {
            CenterName = string.IsNullOrWhiteSpace(centerName) ? "Main Delivery Center" : centerName.Trim();
            Driver = driver;
            _shipments = new Shipment?[20];
            _count = 0;
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    return default;

                return _shipments[index];
            }
            set
            {
                if (index < 0 || index >= _count || value == null)
                    return;

                _shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return default;

                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i] != null &&
                        string.Equals(_shipments[i]!.TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
                    {
                        return _shipments[i];
                    }
                }

                return default;
            }
        }

        public bool AddShipment(Shipment? shipment)
        {
            if (shipment == null || _count >= _shipments.Length)
                return false;

            _shipments[_count] = shipment;
            _count++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i] != null &&
                    string.Equals(_shipments[i]!.TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < _count - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }

                    _shipments[_count - 1] = null;
                    _count--;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine($"{CenterName}");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine($"Driver : {(Driver != null ? Driver.FullName : "Not Assigned")}");
            Console.WriteLine();

            if (_count == 0)
            {
                Console.WriteLine("No shipments stored.");
                return;
            }

            for (int i = 0; i < _count; i++)
            {
                // Dynamic binding: resolved at runtime to each object's PrintShipment() override.
                _shipments[i]?.PrintShipment();
                Console.WriteLine();
            }
        }
    }
}
