using System;
namespace Wu_Athena_HW2.Models
{
	public class WalkupOrder : Order
	{
        private const decimal SALES_TAX_RATE = 0.0875m;

        public WalkupOrder()
        {
            CustomerType = CustomerTypes.Walkup;
        }

        public string CustomerName { get; set; }
		public decimal SalesTax { get; private set; }

		public void CalcTotals()
		{
			CalcSubtotals();

            SalesTax = Subtotal * SALES_TAX_RATE;
            Total = Subtotal + SalesTax;
        }
	}
}

