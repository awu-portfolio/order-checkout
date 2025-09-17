using System;
using System.ComponentModel.DataAnnotations;

namespace Wu_Athena_HW2.Models
{
	public class WholesaleOrder : Order
	{

        public WholesaleOrder()
        {
            CustomerType = CustomerTypes.Wholesale;
        }

        [RegularExpression(@"^[a-zA-Z]*$", ErrorMessage = "Customer code can only contain letters.")]
        [StringLength(4, MinimumLength = 2, ErrorMessage = "Customer code must be between 2 and 4 characters.")]
        public string CustomerCode { get; set; }

        [Range(0, 175, ErrorMessage = "Delivery fee must be between $0-$175.")]
        public decimal DeliveryFee { get; set; }

        public Boolean PreferredCustomer { get; set; }

        public void CalcTotals()
        {
            CalcSubtotals();

            if (PreferredCustomer)
            {
                DeliveryFee = 0;
            }

            Total = Subtotal + DeliveryFee;
        }
    }
}

