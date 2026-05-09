using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace H2BIG.Web.Models
{
    [Table("transactions")]
    public class Transaction
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("customer_id")]
        [Display(Name = "Customer")]
        public int CustomerId { get; set; }

        [Column("rider_id")]
        [Display(Name = "Assigned Rider")]
        public int? RiderId { get; set; }

        [Column("total_amount", TypeName = "decimal(10,2)")]
        [Display(Name = "Total Amount (₱)")]
        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(20)]
        [Column("status")]
        [Display(Name = "Status")]
        public string Status { get; set; } = "pending";

        [Required]
        [StringLength(20)]
        [Column("type")]
        [Display(Name = "Type")]
        public string Type { get; set; } = "walk-in";

        [Column("created_at")]
        [Display(Name = "Date Created")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }

        [ForeignKey("RiderId")]
        public User? Rider { get; set; }

        public ICollection<BottleLedger> BottleLedgerEntries { get; set; } = new List<BottleLedger>();
    }
}
