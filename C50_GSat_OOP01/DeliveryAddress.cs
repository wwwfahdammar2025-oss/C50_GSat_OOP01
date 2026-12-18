namespace C50_GSat_OOP01
{
    // A struct is a VALUE type: copying it creates a completely independent copy.
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        // Constructor that initializes all fields
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        // Returns the complete address as one string, e.g. "15 Tahrir Street, Cairo"
        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }
}
