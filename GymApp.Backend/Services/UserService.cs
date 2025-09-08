using GymApp.Backend.Models;
using GymApp.Backend.Repositories;

namespace GymApp.Backend.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        
        public async Task<IEnumerable<User>> GetAllMembersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();
            return users.Where(u => u.Role == "Member"); // Filtrera endast medlemmar
        }
        
        public async Task<IEnumerable<User>> GetAllTrainersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();
            return users.Where(u => u.Role == "Trainer");
        }
        
        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _userRepository.GetUserByIdAsync(id);
        }
        
        public async Task<User> CreateMemberAsync(User user, string password)
        {
            // Affärslogik: sätt rätt roll och hasha lösenord
            user.Role = "Member";
            user.PasswordHash = HashPassword(password); // Vi implementerar denna senare
            user.CreatedAt = DateTime.UtcNow;
            
            return await _userRepository.CreateUserAsync(user);
        }
        
        public async Task<User> CreateTrainerAsync(User user, string password)
        {
            user.Role = "Trainer";
            user.PasswordHash = HashPassword(password);
            user.CreatedAt = DateTime.UtcNow;
            
            return await _userRepository.CreateUserAsync(user);
        }
        
        public async Task<bool> AuthenticateUserAsync(string email, string password)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user == null) return false;
            
            // Verifiera lösenord (implementeras senare med riktigt hashing)
            return VerifyPassword(password, user.PasswordHash);
        }
        
        // Tillfällig implementation - vi förbättrar detta senare med bcrypt
        private string HashPassword(string password)
        {
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }
        
        private bool VerifyPassword(string password, string hash)
        {
            var hashedInput = HashPassword(password);
            return hashedInput == hash;
        }
    }
}