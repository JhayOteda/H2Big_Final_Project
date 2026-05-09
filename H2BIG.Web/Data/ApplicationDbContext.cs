using Microsoft.EntityFrameworkCore;
using H2BIG.Web.Models;

namespace H2BIG.Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets — each maps to a MySQL table
        public DbSet<User> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<BottleLedger> BottleLedger { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Transaction -> Customer (required)
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Customer)
                .WithMany(c => c.Transactions)
                .HasForeignKey(t => t.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Transaction -> Rider (optional)
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Rider)
                .WithMany(u => u.AssignedDeliveries)
                .HasForeignKey(t => t.RiderId)
                .OnDelete(DeleteBehavior.SetNull);

            // BottleLedger -> Customer
            modelBuilder.Entity<BottleLedger>()
                .HasOne(bl => bl.Customer)
                .WithMany(c => c.BottleLedgerEntries)
                .HasForeignKey(bl => bl.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // BottleLedger -> Transaction
            modelBuilder.Entity<BottleLedger>()
                .HasOne(bl => bl.Transaction)
                .WithMany(t => t.BottleLedgerEntries)
                .HasForeignKey(bl => bl.TransactionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique constraint on username
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // Seed default admin user
            // Password: admin123 — hashed with BCrypt
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Username = "admin",
                PasswordHash = "$2a$11$K2FPkMN0kSGIAcjMFpKiOeDQkGj/SYpFxJZJN/U1Q6FtFBG5GXWWW", // admin123
                Role = "admin",
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 1)
            });
        }
    }
}
