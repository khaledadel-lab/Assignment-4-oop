using System;
using System.Collections.Generic;
using System.Text;

namespace Route_course
{
    internal static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            if (shipment != null)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            if (shipment != null)
            {
                string typeName = shipment switch
                {
                    StandardShipment => "Standard Shipment",
                    ExpressShipment => "Express Shipment",
                    InternationalShipment => "International Shipment",
                    _ => shipment.GetType().Name
                };

                Console.WriteLine($"{typeName} Insurance: {shipment.CalculateInsurance():F2} EGP");
            }
        }
    }
}
