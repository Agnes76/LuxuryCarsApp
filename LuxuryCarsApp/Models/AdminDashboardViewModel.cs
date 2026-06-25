namespace LuxuryCarsApp.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalVehicles { get; set; }
        public int AvailableVehicles { get; set; }
        public int ActiveListings { get; set; }
        public int ReservedVehicles { get; set; }
        public int TotalInquiries { get; set; }
        public int NewInquiriesToday { get; set; }
        public decimal TotalValue { get; set; }
        public List<Inquiry> RecentInquiries { get; set; } = new();
    }
}
