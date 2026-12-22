
using Assiment_OOP4;

namespace AssimentOOP2
{
    internal class DeliveryCenter
    {
      // public Driver Driver {  get; set; }
        public string CenterName {  get; set; }
        private Shipment[] shipments;
        public DeliveryCenter(string centerName)
        {
            shipments = new Shipment[20];
            CenterName = centerName;
        }
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }
        public Shipment this[int index] 
        {
            
            get
            {
                if(index>=0 && index<shipments.Length)
                    return shipments[index];
                return default!;
            }

            set
            {
                if(index>= 0 && index<shipments.Length)
                    shipments[index] = value;
            }

        }
        public Shipment this[string trackingCode]
        {
            get
            {
                for(int i = 0;i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode==trackingCode)
                        return shipments[i];
                }
                return default!;
            }
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int j = 0; j < shipments.Length; j++)
            {
                if (shipments[j] != null && shipments[j].TrackingCode == trackingCode)
                   { shipments[j] = null!;
                    return true;
                   }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                }
            }
        }
        public void PrintInsuranceCosts()
        {
            foreach (var shipment in shipments)
            {
                if (shipment is IInsurable insurable)
                {
                    Console.WriteLine($"{shipment.TrackingCode} Insurance : {insurable.CalculateInsurance()} EGP");
                }
            }
        }
    }
}
