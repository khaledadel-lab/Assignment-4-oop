using System;
using System.Collections.Generic;
using System.Text;
using static Route_course.Program;

namespace Route_course
{
    internal static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment != null)
            {
                shipment.PrintShipment();
            }
        }
    }
}
