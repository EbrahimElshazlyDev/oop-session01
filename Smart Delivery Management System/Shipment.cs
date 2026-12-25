using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Assiginmnentoop1.Smart_Delivery_Management_System
{
    internal struct Shipment
    {
        private string trakingcode;
        private string description;
        private decimal weight;
        private decimal deliveryfee;

       
        public string TrackingCode
        {
            get { return trakingcode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trakingcode = value;
            }
        }
        public string Description
        {             get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                weight=value>0 ? value: weight ;
               
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryfee; }
            private set
            {
                deliveryfee = value > 0 ? value : deliveryfee;
            }
        }
        public DeliveryAddress Destination { get; set; }

        public decimal CalculateDeliveryCost()
        {
            return  deliveryfee +(weight*5);
        }

        public Shipment(string tackingCode)
        {
            this.trakingcode = tackingCode;
            this.description = "UnKnow";
            this.weight = 1;
            this.deliveryfee = 50;
            this.Destination = new DeliveryAddress();
            
        }
        public Shipment(string TackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress destination)
        {
            trakingcode = TackingCode;
            description = Description;
            weight = Weight;
            deliveryfee = DeliveryFee;
            Destination = destination;
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                deliveryfee = newFee;
        }
        public void printShipmentDetails()
        {
            Console.WriteLine($"Tracking Code: {trakingcode}");
            Console.WriteLine($"Description: {description}");
            Console.WriteLine($"Weight: {weight} kg");
            Console.WriteLine($"Delivery Fee: ${deliveryfee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Total Delivery Cost: ${CalculateDeliveryCost()}");
        }
        
        
            

    }
    
}
