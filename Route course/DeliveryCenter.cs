using static Route_course.Program;

namespace Route_course
{
    internal class DeliveryCenter
    {
        private Shipment[] Shipment;
        private string CenterName;

        internal Driver AssignedDriver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public Shipment this[int index]
        {
            get
            {
                if (Shipment != null && index >= 0 && index < Shipment.Length)
                {
                    return Shipment[index];
                }
                return default;
            }
            set
            {
                if (Shipment != null && index >= 0 && index < Shipment.Length)
                {
                    Shipment[index] = value;
                }
            }
        }

        public Shipment this[string TrackingCode]
        {
            get
            {
                if (Shipment != null && !string.IsNullOrWhiteSpace(TrackingCode))
                {
                    for (int i = 0; i < Shipment.Length; i++)
                    {
                        if (Shipment[i] != null && Shipment[i].TrackingCode == TrackingCode)
                        {
                            return Shipment[i];
                        }
                    }
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (Shipment == null)
            {
                Shipment = new Shipment[20];
            }

            for (int i = 0; i < Shipment.Length; i++)
            {
                if (Shipment[i] == null)
                {
                    Shipment[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrEmpty(trackingCode) || Shipment == null)
            {
                return false;
            }

            for (int i = 0; i < Shipment.Length; i++)
            {
                if (Shipment[i] != null && Shipment[i].TrackingCode == trackingCode)
                {
                    Shipment[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine($"Delivery Center: {CenterName}");
            if (AssignedDriver != null)
            {
                AssignedDriver.PrintDriverInfo();
            }
            Console.WriteLine("==========================================");

            if (Shipment != null)
            {
                for (int i = 0; i < Shipment.Length; i++)
                {
                    if (Shipment[i] != null)
                    {
                        Shipment[i].PrintShipment();
                        Console.WriteLine("==========================================");
                    }
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            if (Shipment != null)
            {
                for (int i = 0; i < Shipment.Length; i++)
                {
                    if (Shipment[i] is ITrackable trackableShipment)
                    {
                        Console.WriteLine(trackableShipment.GetTrackingStatus());
                    }
                }
            }
        }
    }
}
    
