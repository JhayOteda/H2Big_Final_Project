using System.ComponentModel.DataAnnotations;

namespace H2BIG.Web.ViewModels
{
    public class RemittanceViewModel
    {
        [Required]
        public int TransactionId { get; set; }

        [Display(Name = "Bottles Delivered")]
        [Range(0, 1000)]
        public int BottlesDelivered { get; set; }

        [Display(Name = "Empty Bottles Collected")]
        [Range(0, 1000)]
        public int EmptiesCollected { get; set; }

        [Display(Name = "Cash Collected (₱)")]
        [Range(0, 999999.99)]
        public decimal CashCollected { get; set; }

        [Display(Name = "Notes")]
        public string? Notes { get; set; }
    }
}
