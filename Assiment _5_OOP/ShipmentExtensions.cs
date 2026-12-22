using Assiment_OOP4;
using AssimentOOP2;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assiment__5_OOP
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            if(shipment is null)
                throw new ArgumentNullException(nameof(shipment));
            string type = shipment.GetType().Name.Replace("Shipment", "");

            string status = ((ITrackable)shipment).GetTrackingStatus();
            return $"{shipment.TrackingCode}|{type}|{shipment.weight}KG|{shipment.TrackingStatus}";
        }
        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment is null)
                throw new ArgumentNullException(nameof(shipment));
            string status = ((ITrackable)shipment).GetTrackingStatus();
            return shipment.TrackingStatus == "Delivered";


        }
    }
}
