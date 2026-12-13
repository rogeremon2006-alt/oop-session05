using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace Assignment_4
{
    public partial class Shipment
    {
        private partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}

