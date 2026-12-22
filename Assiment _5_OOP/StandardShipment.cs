

using Assiment_OOP4;

namespace AssimentOOP2
{
    internal class StandardShipment :Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public override decimal EstimatedCost 
        {
            get {return DeliveryFee + Weight* 5; }
        }


        public override void PrintShipment()
        {
            {
                Console.WriteLine("=========StandardShipment==========");

                Console.WriteLine($"TrackingCode :{TrackingCode}");
                Console.WriteLine($"Description :{Description}");
                Console.WriteLine($"Weight :{Weight} KG");
                Console.WriteLine($"DeliveryFee :{DeliveryFee} EGP");
                Console.WriteLine($"Destination :{Destination}");

                Console.WriteLine($"EstimatedCost :{EstimatedCost} EGP");


            }
        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready";
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}
