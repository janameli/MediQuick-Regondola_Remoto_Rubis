using System;
using System.ComponentModel.DataAnnotations;

namespace MediQuick.Models
{
    public class FirstAidGuide
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, ErrorMessage = "Title must not exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;
        // Valid values: Burns | Choking | Fractures | Bleeding | Drowning | Poisoning | Disaster | Fever

        [Required(ErrorMessage = "Steps are required.")]
        [StringLength(5000, ErrorMessage = "Steps content must not exceed 5000 characters.")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "First-Aid Steps")]
        public string Steps { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Image URL must not exceed 500 characters.")]
        [Display(Name = "Image")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Last Updated")]
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    }
}
