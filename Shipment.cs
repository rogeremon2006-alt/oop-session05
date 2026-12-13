using System;
using System.Collections.Generic;
using System.Text;
using System;

namespace Assignment_4
{
    public partial class Shipment
    {
        private static int _totalShipmentsCreated;

        static Shipment()
        {
            _totalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public string TrackingCode { get; set; }
        public string ShipmentType { get; set; }
        public double Weight { get; set; }
        public DeliveryAddress DeliveryAddress { get; set; }
        public string TrackingStatus { get; private set; }

        public Shipment(string trackingCode, string shipmentType, double weight,
            DeliveryAddress deliveryAddress, string trackingStatus = "In Transit")
        {
            TrackingCode = trackingCode;
            ShipmentType = shipmentType;
            Weight = weight;
            DeliveryAddress = deliveryAddress ?? throw new ArgumentNullException(nameof(deliveryAddress));
            TrackingStatus = trackingStatus;
            _totalShipmentsCreated++;
        }

        public double EstimatedCost()
        {
            double rate = ShipmentType.Equals("Express", StringComparison.OrdinalIgnoreCase) ? 20
                : ShipmentType.Equals("International", StringComparison.OrdinalIgnoreCase) ? 35
                : 10;
            return Weight * rate;
        }

        public Shipment CopyShipment()
        {
            var copy = (Shipment)MemberwiseClone();
            _totalShipmentsCreated++;
            return copy;
        }

        public Shipment ShallowCopy() => CopyShipment();

        public Shipment DeepCopy()
        {
            return new Shipment(TrackingCode, ShipmentType, Weight,
                new DeliveryAddress(DeliveryAddress.City), TrackingStatus);
        }

        internal static void RegisterClone()
        {
            _totalShipmentsCreated++;
        }

        public static int GetTotalShipmentsCreated() => _totalShipmentsCreated;

        public void PrintShipment()
        {
            Console.WriteLine($"{TrackingCode} | {ShipmentType} | {Weight:0.##} KG | {TrackingStatus}");
        }
    }
}

