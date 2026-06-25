using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace LuxuryCarsApp.Models
{
    public class CarFormViewModel
    {
        public int? Id { get; set; }
        [Required] public string Make { get; set; } = string.Empty;
        [Required] public string CarModel { get; set; } = string.Empty;
        [Required] public int Year { get; set; } = DateTime.Now.Year;
        [Required] public decimal Price { get; set; }
        [Required] public int Mileage { get; set; }
        public string FuelType { get; set; } = "Petrol";
        public string Transmission { get; set; } = "Automatic";
        public string Engine { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public IFormFile? Image { get; set; }
    }
}
