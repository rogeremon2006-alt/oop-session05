using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_4
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            return $"{shipment.TrackingCode} | {shipment.ShipmentType} | {shipment.Weight:0.##} KG | {shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.TrackingStatus.Equals("Delivered", System.StringComparison.OrdinalIgnoreCase);
        }
    }
}

