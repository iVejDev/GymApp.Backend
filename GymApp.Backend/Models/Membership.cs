
using System.ComponentModel.DataAnnotations;


namespace GymApp.Backend.Models
{
    // Representerar ett medlemskap
    public class Membership
    {
        public int Id { get; set; }
        
        [Required]
        public int UserId { get; set; } // Vilken användare som äger medlemskapet
        
        [Required]
        [StringLength(50)]
        public string Type { get; set; } = string.Empty; // "Basic", "Premium", "VIP"
        
        [Required]
        public DateTime StartDate { get; set; } //När medlemskapet började
        [Required]
        public DateTime EndDate { get; set; } //När medlemskapet slutar
        
        [Required]
        public decimal MonthlyFee { get; set; } //Månadsavgift i SEK

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        //Länkar till relaterad data (EF Core)
        // virtual = Lazy loading - hämtas först när den behövs
        public virtual User User { get; set; } = null!;
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>(); // Denna rad behövs!
    }
}