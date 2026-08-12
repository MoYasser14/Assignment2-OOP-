using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2_OOP_
{
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            set
            {
                if (!string.IsNullOrWhiteSpace(value)) 
                    destinationCountry = value;

            }
            get
            {
                return destinationCountry;
            }
        }

        public decimal CustomsFee
        {
            set
            {
                if(value >= 0)
                {
                    customsFee = value;
                }
            }
            get 
            { 
                return customsFee; 
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }


    }
}
