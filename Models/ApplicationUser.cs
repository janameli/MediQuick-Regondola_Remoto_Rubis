using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediQuick.Models
{
    public class ApplicationUser
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name must not exceed 100 characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(150, ErrorMessage = "Email must not exceed 150 characters.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required.")]
        [StringLength(20)]
        public string Role { get; set; } = "Patient"; // Admin | HealthWorker | Patient

        [StringLength(100, ErrorMessage = "Barangay must not exceed 100 characters.")]
        public string? Barangay { get; set; }

        [StringLength(20, ErrorMessage = "Contact number must not exceed 20 characters.")]
        [Display(Name = "Contact Number")]
        public string? ContactNumber { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<EmergencyReport> EmergencyReports { get; set; } = new List<EmergencyReport>();
        public ICollection<AppointmentRequest> AppointmentRequests { get; set; } = new List<AppointmentRequest>();
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    }
}
