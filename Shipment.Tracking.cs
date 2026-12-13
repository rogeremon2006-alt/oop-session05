using System;
using System.Collections.Generic;
using System.Text;
using System;

namespace Assignment_4
{
    public partial class Shipment
    {
        private partial void OnTrackingStatusChanged(string newStatus);

        public string GetTrackingStatus() => TrackingStatus;

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                throw new ArgumentException("Tracking status cannot be empty.", nameof(newStatus));

            TrackingStatus = newStatus.Trim();
            OnTrackingStatusChanged(TrackingStatus);
        }
    }
}

