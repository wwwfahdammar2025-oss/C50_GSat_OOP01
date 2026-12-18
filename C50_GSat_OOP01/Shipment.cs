namespace C50_GSat_OOP01
{
    public struct Shipment
    {
        // ---------- Private fields (hidden from the outside) ----------
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;

        // ---------- Properties ----------

        // Read-only from outside the struct: only the struct itself can set it
        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
            }
        }

        // Read/write with validation: invalid value => keep the previous valid value
        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        // Read/write with validation: Weight must be greater than 0
        public double Weight
        {
            get { return _weight; }
            set
            {
                // IsFinite also rejects Infinity (NaN is already rejected by "value > 0")
                if (value > 0 && double.IsFinite(value))
                    _weight = value;
            }
        }

        // Public getter, private setter: DeliveryFee must be greater than 0
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        // Public read/write property (no validation needed)
        public DeliveryAddress Destination { get; set; }

        // Calculated when requested; it is NOT stored in any field
        public decimal EstimatedCost
        {
            get { return DeliveryFee + (decimal)Weight * 5; }
        }

        // ---------- Constructors ----------

        // First constructor: only the tracking code, everything else gets default values
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        // Second constructor: all values are provided
        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            // 1) Start with safe default values, so the object is always valid
            _trackingCode = "UNKNOWN";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = destination;

            // 2) Apply the given values through the properties,
            //    so any invalid value is ignored and the default stays
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        // ---------- Methods ----------

        // Updates the fee only when newFee is greater than 0
        // (the DeliveryFee setter already performs this check)
        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
