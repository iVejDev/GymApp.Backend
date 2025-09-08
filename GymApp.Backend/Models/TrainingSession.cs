using System.ComponentModel.DataAnnotations;

namespace GymApp.Backend.Models
{
    // Representerar Träningspass som tränaren skapar
    public class TrainingSession
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty; // T.ex. "Morgon Yoga"

        
        [StringLength(1000)] 
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public DateTime StartDate { get; set; } // När passet börjar
        [Required]
        public DateTime EndDate { get; set; } // När passet slutar
        
        [Required]
        public int MaxParticipants { get; set; } // max deltagare
        
        [Required]
        public int TrainerId { get; set; } // Vilken tränare som håller passet
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        
        //Länkar till relaterad data (EF Core)
        // virtual = Lazy loading - hämtas först när den behövs
        public virtual User Trainer { get; set; } = null!; // tränaren som skapad
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public object EndTime { get; set; }
        public DateTime StartTime { get; set; }
    }
}