using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediQuick.Models
{
    public class AuditLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string Action { get; set; } = string.Empty;
        // e.g. "Created" | "Updated" | "Deleted" | "StatusChanged" | "Login" | "Logout"

        [Required]
        [StringLength(100)]
        public string Entity { get; set; } = string.Empty;
        // e.g. "FirstAidGuide" | "Clinic" | "EmergencyReport" | "AppointmentRequest" | "ApplicationUser"

        public int EntityId { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // Navigation property
        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }
    }
}
