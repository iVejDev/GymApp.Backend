using Microsoft.EntityFrameworkCore;
using GymApp.Backend.Models;

namespace GymApp.Backend.Data
{
    // DbContext är "bryggan" mellan våra C#-modeller och SQLite-databasen
    public class GymDbContext : DbContext
    {
        // Constructor som tar emot konfiguration (t.ex. databasanslutning)
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }
        
        // DbSet representerar en tabell i databasen
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<TrainingSession> TrainingSessions { get; set; } = null!;
        public DbSet<Booking> Bookings { get; set; } = null!;
        public DbSet<Membership> Memberships { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;
        
        // OnModelCreating konfigurerar hur tabellerna ska skapas
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Konfigurerar relationer mellan tabellerna
            
            // User -> Membership (en-till-en relation)
            modelBuilder.Entity<Membership>()
                .HasOne(m => m.User) // Ett medlemskap tillhör en användare
                .WithOne(u => u.Membership) // En användare har ett medlemskap
                .HasForeignKey<Membership>(m => m.UserId); // UserId är foreign key
            
            // TrainingSession -> User (tränare)
            modelBuilder.Entity<TrainingSession>()
                .HasOne(ts => ts.Trainer)
                .WithMany() // En tränare kan ha många pass
                .HasForeignKey(ts => ts.TrainerId)
                .OnDelete(DeleteBehavior.Restrict); // Hindrar radering av tränare som har pass
            
            // Booking relationer
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Member)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.MemberId)
                .OnDelete(DeleteBehavior.Cascade); // Ta bort bokningar när medlem raderas
            
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.TrainingSession)
                .WithMany(ts => ts.Bookings)
                .HasForeignKey(b => b.TrainingSessionId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Payment -> Membership
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Membership)
                .WithMany(m => m.Payments)
                .HasForeignKey(p => p.MembershipId);
        }
    }
}