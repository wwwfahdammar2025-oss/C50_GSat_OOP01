namespace C50_GSat_OOP01
{
    public struct DeliveryCenter
    {
        private const int Capacity = 10;

        // An empty slot is a "default" Shipment (its TrackingCode is null)
        private Shipment[] _shipments;

        // Always create the center with "new DeliveryCenter()" so the array exists
        public DeliveryCenter()
        {
            _shipments = new Shipment[Capacity];
        }

        // ---------- Integer indexer ----------
        public Shipment this[int index]
        {
            get
            {
                // Invalid index => return default
                if (index < 0 || index >= Capacity)
                    return default;

                return _shipments[index];
            }
            set
            {
                // Invalid index => do nothing
                if (index < 0 || index >= Capacity)
                    return;

                _shipments[index] = value;
            }
        }

        // ---------- String indexer (search by tracking code) ----------
        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return default;

                // Return the first shipment with the matching tracking code
                foreach (Shipment shipment in _shipments)
                {
                    if (shipment.TrackingCode == trackingCode)
                        return shipment;
                }

                // Not found
                return default;
            }
        }

        // ---------- Methods ----------

        // Adds the shipment to the first available position.
        // Returns true if added, false if the center is full.
        public bool AddShipment(Shipment shipment)
        {
            // A default shipment (no tracking code) is not a real shipment
            if (string.IsNullOrWhiteSpace(shipment.TrackingCode))
                return false;

            for (int i = 0; i < Capacity; i++)
            {
                // Empty slot => store the shipment here
                if (string.IsNullOrWhiteSpace(_shipments[i].TrackingCode))
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }

            // No empty slot was found
            return false;
        }
    }
}
