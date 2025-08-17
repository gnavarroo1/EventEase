using System.ComponentModel.DataAnnotations;

namespace EventEase.Data.Models
{
    public class Event
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public DateTime Date { get; set; }
        
        [MaxLength(300)]
        public string Location { get; set; } = string.Empty;
        
        [Required]
        public int MaxAttendees { get; set; }
        
        public int CurrentAttendees { get; set; } = 0;
        
        [MaxLength(500)]
        public string ImageUrl { get; set; } = string.Empty;
        
        [MaxLength(50)]
        public string Category { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navegación
        public virtual ICollection<Registration> Registrations { get; set; } = new List<Registration>();
        
        // Propiedades calculadas
        public bool IsFull => CurrentAttendees >= MaxAttendees;
        public bool IsUpcoming => Date > DateTime.Now;
        public string StatusText => IsFull ? "Completo" : IsUpcoming ? "Disponible" : "Finalizado";
    }
}
