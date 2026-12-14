namespace OOP_Session03
{
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment? shipment)
        {
            if (shipment == null)
            {
                Console.WriteLine("Invalid shipment.");
                return;
            }

            // Dynamic binding: invokes the override matching the runtime type.
            shipment.PrintShipment();
        }
    }
}
