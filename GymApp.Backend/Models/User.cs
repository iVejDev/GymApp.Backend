

using System.ComponentModel.DataAnnotations;

namespace GymApp.Backend.Models
{
    // Representerar alla användare i systemet (medlemmar, tränare, admins
    public class User
    {
        public int Id { get; set; }
        
        [Required] // måste fyllas i
        [StringLength(100)] // max 100 tecken
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress] // Giltig e-post
        public string Email { get; set; } = string.Empty;
        
        [Required]
        public string PasswordHash { get; set; } = string.Empty; // krypterat lösenord

        [Required] public string Role { get; set; } = "Member"; // "Member", "Trainer", "Admin"

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // När kontot skapas
        public bool IsActive { get; set; } = true; // om kontot är aktivt
        
        //Länkar till relaterad data (EF Core)
        // virtual = Lazy loading - hämtas först när den behövs
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public virtual Membership? Membership { get; set; }
    }
}