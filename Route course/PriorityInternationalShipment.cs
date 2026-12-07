using System;
using System.Collections.Generic;
using System.Text;
using static Route_course.Program;

namespace Route_course
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description,
        decimal weight, decimal deliveryFee,
        DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"Priority Customs Report for {TrackingCode} -> Destination: {DestinationCountry}, Fee: {CustomsFee} EGP");
        }
    }
}
