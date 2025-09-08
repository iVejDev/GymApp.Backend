using GymApp.Backend.Models;

namespace GymApp.Backend.Repositories
{
    public interface ITrainingSessionRepository
    {
        Task<IEnumerable<TrainingSession>> GetAllSessionsAsync(); // Alla pass
        Task<IEnumerable<TrainingSession>> GetUpcomingSessionsAsync(); // Framtida pass
        Task<IEnumerable<TrainingSession>> GetSessionsByTrainerAsync(int trainerId); // Pass för specifik tränare
        Task<TrainingSession?> GetSessionByIdAsync(int id);
        Task<TrainingSession> CreateSessionAsync(TrainingSession session);
        Task<TrainingSession> UpdateSessionAsync(TrainingSession session);
        Task<bool> DeleteSessionAsync(int id);
        Task<int> GetAvailableSpotsAsync(int sessionId); // Antal lediga platser
    }
}