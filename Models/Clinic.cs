using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediQuick.Models
{
    public class Clinic
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Clinic name is required.")]
        [StringLength(200, ErrorMessage = "Name must not exceed 200 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(300, ErrorMessage = "Address must not exceed 300 characters.")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Barangay is required.")]
        [StringLength(100, ErrorMessage = "Barangay must not exceed 100 characters.")]
        public string Barangay { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact number is required.")]
        [StringLength(20, ErrorMessage = "Contact number must not exceed 20 characters.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Latitude is required.")]
        [Range(-90.0, 90.0, ErrorMessage = "Latitude must be between -90 and 90.")]
        public double Latitude { get; set; }

        [Required(ErrorMessage = "Longitude is required.")]
        [Range(-180.0, 180.0, ErrorMessage = "Longitude must be between -180 and 180.")]
        public double Longitude { get; set; }

        [StringLength(200, ErrorMessage = "Operating hours must not exceed 200 characters.")]
        [Display(Name = "Operating Hours")]
        public string? OperatingHours { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<AppointmentRequest> AppointmentRequests { get; set; } = new List<AppointmentRequest>();
    }
}
