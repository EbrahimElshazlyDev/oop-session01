using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Assiginmnentoop1.Smart_Delivery_Management_System
{
    internal struct DeliveryCenter
    {
        #region Fileds
        private int size;
        private Shipment[] shipments;

        #endregion

        #region ctor
        public int Size {get;  }
        public DeliveryCenter(int Size)
        {
            size = Size;
            this.Size = Size;
            shipments = new Shipment[Size];
        }
        #endregion

        #region Indexer
        public Shipment this[int position]
        {
            get
            {
                if (shipments != null && position >= 0 && position < shipments.Length)
                {
                    return shipments[position];
                }

                return default;
            }

            set
            {
                if (shipments != null &&position >= 0 && position < shipments.Length)
                {
                     shipments[position]=value;
                }

            }

        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (shipments != null)
                {
                    for (int i = 0; i < shipments.Length; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                        {
                            return shipments[i];
                        }
                    }

                }
                return default;

                
            } 
           set
            {
                if (shipments != null)
                {
                    for (int i = 0; i < shipments.Length; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                        {
                             shipments[i]=value;
                        }
                    }

                }
            }
            

           

        }
        public bool AddShipment(Shipment shipment)

        {
            
            
                for(int i = 0; i < shipments.Length;i++)
                {
                    if (string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
                    {
                        shipments[i] = shipment;
                        return true;
                    }
                }
           
            return false;
        }

        #endregion




    }
}
