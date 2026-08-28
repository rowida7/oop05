using oop05;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop05
{
    internal class StandardShipment : Shipment
    {
        #region Constructors
        public StandardShipment() { }

        //Constructor Chaining
        public StandardShipment(string trackingCode, string description, double weight, double deliveryFree, DeliveryAddress destination)
           : base(trackingCode, description, weight, deliveryFree, destination) { }

        #endregion


        public override string GetTrackingStatus()
        {
            return $"Ready";
        }

        
    }
}
