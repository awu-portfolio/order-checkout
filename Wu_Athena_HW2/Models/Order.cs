using System;
using System.ComponentModel.DataAnnotations;

namespace Wu_Athena_HW2.Models
{

    public enum CustomerTypes
    {
        Walkup,
        Wholesale
    }

    public abstract class Order
	{
        public const decimal HARDBACK_PRICE = 19.0m;
        public const decimal PAPERBACK_PRICE = 7.0m;

        public CustomerTypes CustomerType { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "The number of hardbacks cannot be negative.")]
        public Int32 NumberOfHardbacks { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "The number of paperbacks cannot be negative.")]
        public Int32 NumberOfPaperbacks { get; set; }

        public decimal HardbackSubtotal { get; protected set; }
        public decimal PaperbackSubtotal { get; protected set; }
        public decimal Subtotal { get; protected set; }
        public decimal Total { get; protected set; }
        public Int32 TotalItems { get; protected set; }

        public void CalcSubtotals()
        {
            HardbackSubtotal = HARDBACK_PRICE * NumberOfHardbacks;
            PaperbackSubtotal = PAPERBACK_PRICE * NumberOfPaperbacks;
            Subtotal = HardbackSubtotal + PaperbackSubtotal;
            TotalItems = NumberOfHardbacks + NumberOfPaperbacks;
        }
    }
}
