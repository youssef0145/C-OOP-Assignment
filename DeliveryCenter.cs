using System;
using System.Collections.Generic;
using System.Text;

namespace C__OOP_Assignment
{
    public class DeliveryCenter
    {
        public string CenterName { get; set; }
        public Driver? Driver { get; set; }
        private Shipment?[] _shipments = new Shipment?[20];

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                    return _shipments[index];
                return default;
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] != null && _shipments[i]!.TrackingCode == trackingCode)
                        return _shipments[i];
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i]!.TrackingCode == trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("=======================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("=======================================\n");

            if (Driver != null)
            {
                Console.WriteLine($"Driver : {Driver.FullName}\n");
            }

            foreach (Shipment? shipment in _shipments)
            {
                if (shipment != null)
                {
                    Console.WriteLine("---------------------------------------\n");
                    shipment.PrintShipment();
                    Console.WriteLine();
                }
            }
        }
    }
}