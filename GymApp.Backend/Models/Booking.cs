
namespace GymApp.Backend.Models
{
    // Representerar en bokning - när en medlem bokar ett pass
    public class Booking
    {
        public int Id { get; set; }
        
        public int MemberId { get; set; } // Vilken medlem som bokar
        public int TrainingSessionId { get; set; } //Vilket pass som bokas
        
        public DateTime BookedAt { get; set; } = DateTime.UtcNow; //När bokningen gjordes
        public bool IsActive { get; set; } = true; // Om bokningen är aktiv (inte avbokad)
        
        //Länkar till relaterad data (EF Core)
        // virtual = Lazy loading - hämtas först när den behövs
        public virtual User Member { get; set; } = null!; // Medlem som bokar
        public virtual TrainingSession TrainingSession { get; set; } = null!; // Pass som bokas
    }
}