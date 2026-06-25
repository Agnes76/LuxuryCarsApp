using System.ComponentModel.DataAnnotations;

namespace LuxuryCarsApp.Models
{
    public class InquiryFormViewModel
    {
        [Required(ErrorMessage = "Full name is required")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vehicle of interest is required")]
        [Display(Name = "Vehicle of Interest")]
        public string VehicleOfInterest { get; set; } = string.Empty;

        public int? VehicleId { get; set; }

        [Required(ErrorMessage = "Please tell us a bit about your requirements")]
        public string Message { get; set; } = string.Empty;

        public Car? SelectedVehicle { get; set; }
    }

    public class InquiryResponseViewModel
    {
        
        public string FullName { get; set; } 
        public string Email { get; set; }
        public string Phone { get; set; } 
        public string VehicleOfInterest { get; set; } 

        public int? VehicleId { get; set; }
        public string Message { get; set; } 

        public Car? SelectedVehicle { get; set; }
    }
}

