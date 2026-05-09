using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace H2BIG.Web.Models
{
    [Table("customers")]
    public class Customer
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        [Column("full_name")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(15)]
        [Display(Name = "Contact No.")]
        [Column("contact_no")]
        public string? ContactNo { get; set; }

        [Display(Name = "Address")]
        [Column("address")]
        public string? Address { get; set; }

        [Display(Name = "Bottle Debt")]
        [Column("bottle_debt")]
        public int BottleDebt { get; set; } = 0;

        // Navigation Properties
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<BottleLedger> BottleLedgerEntries { get; set; } = new List<BottleLedger>();
    }
}
