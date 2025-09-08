using Microsoft.EntityFrameworkCore;
using GymApp.Backend.Data;
using GymApp.Backend.Models;

namespace GymApp.Backend.Repositories
{
    // Konkret implementation av IUserRepository
    public class UserRepository : IUserRepository
    {
        private readonly GymDbContext _context; // Databasanslutning injiceras
        
        public UserRepository(GymDbContext context)
        {
            _context = context;
        }
        
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            // Hämta alla användare och inkludera relaterad data (Membership, Bookings)
            return await _context.Users
                .Include(u => u.Membership) // Ladda medlemskapsinformation
                .Include(u => u.Bookings) // Ladda alla bokningar
                .Where(u => u.IsActive) // Endast aktiva användare
                .ToListAsync(); // Kör SQL-frågan asynkront
        }
        
        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users
                .Include(u => u.Membership)
                .Include(u => u.Bookings)
                .FirstOrDefaultAsync(u => u.Id == id && u.IsActive);
                // FirstOrDefaultAsync returnerar null om ingen hittas
        }
        
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Membership)
                .FirstOrDefaultAsync(u => u.Email == email && u.IsActive);
        }
        
        public async Task<User> CreateUserAsync(User user)
        {
            _context.Users.Add(user); // Lägg till i minnet (ännu ej sparad)
            await _context.SaveChangesAsync(); // Spara till databas
            return user; // Returnera användaren (nu med Id från databasen)
        }
        
        public async Task<User> UpdateUserAsync(User user)
        {
            _context.Users.Update(user); // Markera som modifierad
            await _context.SaveChangesAsync();
            return user;
        }
        
        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await GetUserByIdAsync(id);
            if (user == null) return false;
            
            user.IsActive = false; // Soft delete - markera som inaktiv istället för att radera
            await _context.SaveChangesAsync();
            return true;
        }
    }
}