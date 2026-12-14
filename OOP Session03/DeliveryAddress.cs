namespace OOP_Session03
{
    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = string.IsNullOrWhiteSpace(city) ? "Unknown" : city.Trim();
            Street = string.IsNullOrWhiteSpace(street) ? "Unknown" : street.Trim();
            BuildingNumber = buildingNumber > 0 ? buildingNumber : 0;
        }

        public string GetFullAddress()
        {
            return $"City: {City}, Street: {Street}, BuildingNumber: {BuildingNumber}";
        }
    }
}
