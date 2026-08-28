using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace oop05
{
    //Convert Shipment into an Abstract Class
    internal class Shipment
    {
        #region Static Field
        static int TotalShipmentsCreated;
        #endregion

        #region Static Constructor
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }
        #endregion

        #region Static Method
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
        #endregion

        #region Object Copying
        public Shipment CopyShipment()
        {
            Shipment copy = new Shipment(TrackingCode, Description, Weight, DeliveryFee, Destination);
            return copy;

        }
        #endregion


        #region Shallow Copy
        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }
        #endregion

        #region Deep Copy
        public Shipment DeepCopy()
        {
            Shipment copy = ShallowCopy();
            copy.Destination = Destination is null ? new DeliveryAddress()
                : new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);

            return copy;
        }
        #endregion



        public Shipment()
        {
            TotalShipmentsCreated++;
        }

        #region first constructor overloading to Shipment
        public Shipment(string trackingCode)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
                this.trackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Cairo", "Salah Salem", 55);
            TotalShipmentsCreated++;
        }
        #endregion



        #region second constructor overloading to Shipment
        public Shipment(string trackingCode, string description, double weight, double deliveryFree, DeliveryAddress destination)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
                this.trackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFree;
            Destination = destination;
            TotalShipmentsCreated++;
        }
        #endregion

        public virtual string GetTrackingStatus()
        {
            return "";
        }

        #region Q4: Shipment 
        private string? trackingCode;
        private string? description;
        private double weight;
        private double deliveryFee;
        private DeliveryAddress? destination;

        public string TrackingCode { get { return trackingCode; } }
        public string Description { get { return description; } set { if (!string.IsNullOrWhiteSpace(value)) description = value; } }
        public double Weight { get { return weight; } set { if (value > 0) weight = value; } }
        public double DeliveryFee { get { return deliveryFee; } private set { if (value > 0) deliveryFee = value; } }

        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }

        #region part3
        //UpdateDeliveryFee(double newFee): updates the fee only when newFee is greater than 0.

        public void UpdateDeliveryFee(double newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }


        #region Update the Shipment Class
        public void UpdateWeight(double newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(double newWeight, double extraPackageWeight)
        {
            Weight = newWeight + extraPackageWeight;
        }
        #endregion


        #endregion
        #endregion

    }
}
