
using System.Diagnostics.Metrics;
using System.Runtime.InteropServices;

namespace AssimentOOP2
{
    internal abstract partial class Shipment
    {
        string trackingCode;
        string description;
        public decimal weight;
        decimal deliveryFee;
        public static int totalShipmentCreated;
        static Shipment()
        {
            totalShipmentCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }
        public static int GetTotalShipmentsCreated()
        {
            return totalShipmentCreated;
        }
        public Shipment(string trackingcode)
        {
            //trackingcode = "Unknown";
            trackingCode = trackingcode;
            description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
            totalShipmentCreated++;

        }
        public Shipment(string trackingCode, string description,
    decimal weight, decimal deliveryFee,
    DeliveryAddress destination) : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }



        public DeliveryAddress Destination{get ; set ;}
        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
           private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }
        public string Description
        {
             set 
            { if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
            get
            {
                return description;
            }
        }
        public decimal Weight
        {
            set
            {
                if (value > 0)
                    weight = value;
            }
            get { return weight; }
        }

       
        public decimal DeliveryFee
        {
             set
            {
                if (value > 0)
                    deliveryFee = value;
            }
            get { return deliveryFee; }
        }
        public abstract decimal EstimatedCost {  get; }
        //{
        //    get { return deliveryFee + Weight * 5; }
        //}
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee=newFee ;
        }
        public void UpdateWeight(decimal newWeight)
        {
            if(newWeight > 0)
            Weight = newWeight ;
        }
        public void UpdateWeight( decimal newWeight, decimal packingWeight)
        {
            if (newWeight < 0)
                newWeight=0;
            if(packingWeight < 0)
                packingWeight = 0 ;
            Weight=packingWeight + newWeight;
        }
        #region Assiment5
        public Shipment CopyShipment()
        {
            
            Shipment result = (Shipment)MemberwiseClone();

            return result;

        }
        public override string ToString()
        {
            return $"{trackingCode},{Description},{Weight},{DeliveryFee},{Destination} ";
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        
        }

        public Shipment DeepCopy()
        {
            Shipment result = (Shipment)MemberwiseClone();
            result.Destination = new DeliveryAddress(Destination.City,Destination.Street, Destination.BuildingNumber);
            return result;

        }
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }


        #endregion


        public abstract void PrintShipment();
        //{
        //    Console.WriteLine($"TrackingCode :{TrackingCode}");
        //    Console.WriteLine($"Description :{Description}");
        //    Console.WriteLine($"Weight :{Weight} KG");
        //    Console.WriteLine($"DeliveryFee :{DeliveryFee} EGP");
            //Console.WriteLine($"Destination :{Destination}");

           // Console.WriteLine($"EstimatedCost :{EstimatedCost} EGP");


       // }
    }
}

