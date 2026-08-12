using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment2_OOP_
{
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;
        public decimal ExtraFee
        {
            set
            {
                if(value >= 0)
                {
                    extraFee = value;
                }
            }
            get
            {
                return extraFee;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5 ) + ExtraFee;
            }
        }

    }
}
