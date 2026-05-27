using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MediQuick.Filters;

namespace MediQuick.Models
{
    public class AppointmentRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Please select a clinic.")]
        public int ClinicId { get; set; }

        [Required(ErrorMessage = "Please select a preferred date.")]
        [DataType(DataType.Date)]
        [Display(Name = "Requested Date")]
        [FutureDate]
        public DateTime RequestedDate { get; set; }

        [StringLength(500, ErrorMessage = "Notes must not exceed 500 characters.")]
        [DataType(DataType.MultilineText)]
        public string? Notes { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending | Confirmed | Cancelled

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        [ForeignKey("ClinicId")]
        public Clinic? Clinic { get; set; }
    }
}
