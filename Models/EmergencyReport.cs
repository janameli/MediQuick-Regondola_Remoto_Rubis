using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediQuick.Models
{
    public class EmergencyReport
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Please describe the emergency.")]
        [StringLength(1000, ErrorMessage = "Description must not exceed 1000 characters.")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [StringLength(300, ErrorMessage = "Location name must not exceed 300 characters.")]
        [Display(Name = "Location")]
        public string? LocationName { get; set; }

        [Range(-90.0, 90.0, ErrorMessage = "Invalid latitude value.")]
        public double? Latitude { get; set; }

        [Range(-180.0, 180.0, ErrorMessage = "Invalid longitude value.")]
        public double? Longitude { get; set; }

        [Display(Name = "Reported At")]
        public DateTime ReportedAt { get; set; } = DateTime.UtcNow;

        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending | Resolved

        // Navigation property
        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }
    }
}
