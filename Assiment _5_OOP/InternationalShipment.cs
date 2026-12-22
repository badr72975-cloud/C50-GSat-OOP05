

using Assiment_OOP4;

namespace AssimentOOP2
{
    internal class InternationalShipment : Shipment,ITrackable,IInsurable
    {
        private string destinationCountry = "unknown";
        private decimal customsFee;

        public InternationalShipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFee, string destinationCountry)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public decimal CustomsFee
        {
            get => customsFee;
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }
        public string DestinationCountry
        {
            get => destinationCountry;

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;

            }

        }
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5 + CustomsFee; }
        }
        public string GetTrackingStatus()
        {
            return $"Delivered.";

        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("=========InternationalShipment==========");
            Console.WriteLine($"TrackingCode :{TrackingCode}");
            Console.WriteLine($"Description :{Description}");
            Console.WriteLine($"Weight :{Weight} KG");
            Console.WriteLine($"DeliveryFee :{DeliveryFee} EGP");
            Console.WriteLine($"Destination :{Destination}");


            Console.WriteLine($"EstimatedCost :{EstimatedCost} EGP");

            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee : {CustomsFee} EGP");
            Console.WriteLine("=========GetTrackingStatus==========");

        }
        public virtual void GenerateCustomsReport()
        {

        }
    }
}
