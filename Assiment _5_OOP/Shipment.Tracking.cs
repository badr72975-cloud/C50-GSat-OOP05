using System;
using System.Collections.Generic;
using System.Text;

namespace AssimentOOP2
{
    internal partial class Shipment
    {
        public string TrackingStatus { get; private set; } = "Created";

        public void UpdateTrackingStatus(string status)
        {
            if (!string.IsNullOrWhiteSpace(status))
            {
                TrackingStatus = status.Trim();
                OnTrackingStatusChanged(TrackingStatus);
            }
        }
        partial void OnTrackingStatusChanged(string newStatus);

       
    }
}
