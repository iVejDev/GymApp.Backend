using GymApp.Backend.Models;

namespace GymApp.Backend.Services
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllMembersAsync(); // Endast medlemmar
        Task<IEnumerable<User>> GetAllTrainersAsync(); // Endast tränare
        Task<User?> GetUserByIdAsync(int id);
        Task<User> CreateMemberAsync(User user, string password);
        Task<User> CreateTrainerAsync(User user, string password);
        Task<bool> AuthenticateUserAsync(string email, string password);
    }
}