using System.ComponentModel.DataAnnotations;

namespace GymApp.Backend.Models
{
    // Denna klass representerar betalningar som medlemmar gör
    public class Payment
    {
        public int Id { get; set; }
        
        [Required]
        public int MembershipId { get; set; } // Vilken medlemskap betalningen gäller
        
        [Required]
        public decimal Amount { get; set; } // Belopp i SEK

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // "Pending", "Completed", "Failed"

        [StringLength(100)] public string PaymentMethod { get; set; } = string.Empty; // "Card", "Swish", etc.
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        //Länkar till relaterad data (EF Core)
        // virtual = Lazy loading - hämtas först när den behövs
        public virtual Membership Membership { get; set; } = null!;
    }
}

