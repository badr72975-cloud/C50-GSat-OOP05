
using AssimentOOP2;

namespace Assiment_OOP4
{
    internal class DeliveryReport
    {
       public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }
        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"Insurance Cost : {shipment.CalculateInsurance()} EGP");
        }

        //internal void PrintInsurance(InternationalShipment internationalShipment)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
