using oop05;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop05
{
    internal class ExpressShipment : Shipment
    {
        private double extraFee;
        public double ExtraFee
        {
            get;
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }
        #region Constructors
        public ExpressShipment(string trackingCode, string description, double weight,
                   double deliveryFree, DeliveryAddress destination, double extraFee)
                   : base(trackingCode, description, weight, deliveryFree, destination)
        {
            ExtraFee = extraFee;
        }

        public ExpressShipment() { }
        #endregion
        // Constructor Chaining


        public override string GetTrackingStatus()
        {
            return $"Out for Delivery";
        }
    }
}
