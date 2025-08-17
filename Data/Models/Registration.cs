using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Data.Models
{
    public class Registration
    {
        public int Id { get; set; }
        
        [Required]
        public int EventId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(200)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;
        
        [MaxLength(100)]
        public string Company { get; set; } = string.Empty;
        
        [MaxLength(100)]
        public string Position { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string SpecialRequirements { get; set; } = string.Empty;
        
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
        
        public bool IsConfirmed { get; set; } = false;
        
        // Navegación
        [ForeignKey("EventId")]
        public virtual Event Event { get; set; } = null!;
        
        // Propiedades calculadas
        public string FullName => $"{FirstName} {LastName}";
    }
}
