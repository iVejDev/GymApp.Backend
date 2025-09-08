using GymApp.Backend.Models;

namespace GymApp.Backend.Repositories
{
    // Interface definierar vilka metoder som måste finnas (kontrakt)
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllUsersAsync(); // Hämta alla användare
        Task<User?> GetUserByIdAsync(int id); // Hämta en specifik användare
        Task<User?> GetUserByEmailAsync(string email); // Hämta användare via email
        Task<User> CreateUserAsync(User user); // Skapa ny användare
        Task<User> UpdateUserAsync(User user); // Uppdatera användare
        Task<bool> DeleteUserAsync(int id); // Radera användare
    }
}