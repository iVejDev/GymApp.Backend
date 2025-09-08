using GymApp.Backend.Models;

namespace GymApp.Backend.Services
{
    public interface ITrainingSessionService
    {
        Task<IEnumerable<TrainingSession>> GetUpcomingSessionsAsync();
        Task<IEnumerable<TrainingSession>> GetSessionsByTrainerAsync(int trainerId);
        Task<TrainingSession?> GetSessionByIdAsync(int id);
        Task<TrainingSession> CreateSessionAsync(TrainingSession session);
        Task<TrainingSession> UpdateSessionAsync(int sessionId, TrainingSession updatedSession);
        Task<bool> DeleteSessionAsync(int sessionId, int trainerId);
        Task<bool> CanUserBookSessionAsync(int sessionId, int userId);
        Task<int> GetAvailableSpotsAsync(int sessionId);
    }
}