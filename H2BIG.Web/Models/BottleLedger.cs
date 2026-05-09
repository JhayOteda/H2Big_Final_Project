using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace H2BIG.Web.Models
{
    [Table("bottle_ledger")]
    public class BottleLedger
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("customer_id")]
        public int CustomerId { get; set; }

        [Column("transaction_id")]
        public int TransactionId { get; set; }

        [Column("bottles_out")]
        [Display(Name = "Bottles Out")]
        public int BottlesOut { get; set; } = 0;

        [Column("bottles_in")]
        [Display(Name = "Bottles In")]
        public int BottlesIn { get; set; } = 0;

        [Column("recorded_at")]
        [Display(Name = "Recorded At")]
        public DateTime RecordedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }

        [ForeignKey("TransactionId")]
        public Transaction? Transaction { get; set; }
    }
}
