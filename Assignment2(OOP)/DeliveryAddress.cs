namespace Assignment2_OOP_
{
    public struct DeliveryAddress
    {
        public string city;
        public string Street;
        public int BuildingNumber;
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
        public string GetFullAddress()
        {
            return $"City: {city} Street: {Street} BuildingNumber: {BuildingNumber}";
        }
    }
}
