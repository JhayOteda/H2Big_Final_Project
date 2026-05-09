using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace H2BIG.Web.Models
{
    [Table("products")]
    public class Product
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(100)]
        [Display(Name = "Product Name")]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required.")]
        [Column("price", TypeName = "decimal(10,2)")]
        [Display(Name = "Price (₱)")]
        [Range(0.01, 99999.99, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }

        [Display(Name = "Stock Qty")]
        [Column("stock_qty")]
        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")]
        public int StockQty { get; set; } = 0;

        [Column("is_active")]
        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    }
}
