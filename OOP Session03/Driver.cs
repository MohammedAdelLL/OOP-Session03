namespace OOP_Session03
{
    public class Driver
    {
        private int _driverId;
        private string _fullName = "Unknown";
        private string _phoneNumber = "Unknown";

        public int DriverId
        {
            get => _driverId;
            set
            {
                if (value > 0)
                    _driverId = value;
            }
        }

        public string FullName
        {
            get => _fullName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _fullName = value.Trim();
            }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _phoneNumber = value.Trim();
            }
        }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            _driverId = 1;
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }

        public void PrintDriver()
        {
            Console.WriteLine($"Driver ID    : {DriverId}");
            Console.WriteLine($"Full Name    : {FullName}");
            Console.WriteLine($"Phone Number : {PhoneNumber}");
        }
    }
}
