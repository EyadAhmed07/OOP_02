using OOP_02.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_02.Classes.Inheritance
{
    internal class StandardShipment:Shipment
    {
        public StandardShipment(string trackingcode, string description, double weight, decimal deliveryFee, DeliveryAddress destination) 
            :base(trackingcode, description, weight, deliveryFee, destination)
        {

        }

       
    }
}
