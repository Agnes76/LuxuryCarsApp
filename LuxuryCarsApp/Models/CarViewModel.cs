namespace LuxuryCarsApp.Models
{
    public class CarViewModel
    {
        public int Id { get; set; }
        public string Make { get; set; } = string.Empty;
        public string CarModel { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Price { get; set; }
        public int Mileage { get; set; }
        public string Description { get; set; }
        public string FuelType { get; set; } = "Petrol";
        public string Transmission { get; set; } = "Automatic";
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        public bool IsFeatured { get; set; } = false;

        public string DisplayName => $"{Make} {CarModel}";
        public string FormattedPrice => Price.ToString("C0", System.Globalization.CultureInfo.GetCultureInfo("en-US"));
        public string FormattedMileage => $"{Mileage:N0} mi";

        // Full URL built from the relative path
        public string FullImageUrl => string.IsNullOrWhiteSpace(ImageUrl)
            ? "/images/placeholder-vehicle.jpg"
            : $"https://luxurycarsapi-e5ddc6fzbxghg9h5.uaenorth-01.azurewebsites.net/{ImageUrl}";
    }
}
