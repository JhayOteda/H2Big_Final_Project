using System.ComponentModel.DataAnnotations;

namespace H2BIG.Web.ViewModels
{
    public class SaleViewModel
    {
        [Required(ErrorMessage = "Please select a customer.")]
        [Display(Name = "Customer")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Please select a product.")]
        [Display(Name = "Product")]
        public int ProductId { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000.")]
        [Display(Name = "Quantity")]
        public int Quantity { get; set; } = 1;

        [Display(Name = "Bottles Out (to customer)")]
        [Range(0, 1000)]
        public int BottlesOut { get; set; } = 0;

        [Display(Name = "Bottles In (returned empties)")]
        [Range(0, 1000)]
        public int BottlesIn { get; set; } = 0;

        [Display(Name = "Transaction Type")]
        public string Type { get; set; } = "walk-in";
    }
}
