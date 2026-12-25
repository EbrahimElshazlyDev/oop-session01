using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace C_Assiginmnentoop1.Smart_Delivery_Management_System
{
    internal struct DeliveryAddress
    {
        public string city;
        public string street;
        public int number;
        public DeliveryAddress(string City , string Street, int Number)

        {
            city = City;
            street = Street;
            number = Number;
        }
        public  string GetFullAddress()
        {      
            return $"{number} {street}, {city}";
        }   
       
    }
    
}
