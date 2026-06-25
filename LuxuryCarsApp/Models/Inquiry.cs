namespace LuxuryCarsApp.Models
{
    public class Inquiry
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string VehicleOfInterest { get; set; } = string.Empty;
        public int? VehicleId { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; } = DateTime.Now;
        public string Status { get; set; } = "New"; // New, Contacted, Closed
    }
}
