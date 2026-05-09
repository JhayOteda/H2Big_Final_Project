namespace H2BIG.Web.ViewModels
{
    public class DashboardViewModel
    {
        // Counts
        public int TotalCustomers { get; set; }
        public int TotalProducts { get; set; }
        public int TotalTransactionsToday { get; set; }
        public int PendingDeliveries { get; set; }

        // Financials
        public decimal TotalSalesToday { get; set; }
        public decimal TotalSalesThisMonth { get; set; }

        // Bottle Stats
        public int TotalBottlesOut { get; set; }
        public int TotalBottlesIn { get; set; }
        public int NetBottleDebt { get; set; }

        // Recent Activity
        public List<RecentTransactionItem> RecentTransactions { get; set; } = new();
    }

    public class RecentTransactionItem
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
