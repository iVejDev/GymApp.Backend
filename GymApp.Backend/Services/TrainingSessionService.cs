using GymApp.Backend.Models;
using GymApp.Backend.Repositories;

namespace GymApp.Backend.Services
{
    public class TrainingSessionService : ITrainingSessionService
    {
        private readonly ITrainingSessionRepository _sessionRepository;
        private readonly IUserRepository _userRepository;
        
        public TrainingSessionService(ITrainingSessionRepository sessionRepository, IUserRepository userRepository)
        {
            _sessionRepository = sessionRepository;
            _userRepository = userRepository;
        }
        
        public async Task<IEnumerable<TrainingSession>> GetUpcomingSessionsAsync()
        {
            return await _sessionRepository.GetUpcomingSessionsAsync();
        }
        
        public async Task<IEnumerable<TrainingSession>> GetSessionsByTrainerAsync(int trainerId)
        {
            return await _sessionRepository.GetSessionsByTrainerAsync(trainerId);
        }
        
        public async Task<TrainingSession?> GetSessionByIdAsync(int id)
        {
            return await _sessionRepository.GetSessionByIdAsync(id);
        }
        
        public async Task<TrainingSession> CreateSessionAsync(TrainingSession session)
        {
            // Enkel validering utan DateTime-jämförelser
            var trainer = await _userRepository.GetUserByIdAsync(session.TrainerId);
            if (trainer == null || trainer.Role != "Trainer")
            {
                throw new UnauthorizedAccessException("Endast tränare kan skapa träningspass");
            }
            
            // Sätt metadata utan tidsvalidering (tillfälligt)
            session.CreatedAt = DateTime.UtcNow;
            session.IsActive = true;
            
            return await _sessionRepository.CreateSessionAsync(session);
        }
        
        public async Task<TrainingSession> UpdateSessionAsync(int sessionId, TrainingSession updatedSession)
        {
            var existingSession = await _sessionRepository.GetSessionByIdAsync(sessionId);
            if (existingSession == null)
            {
                throw new ArgumentException("Träningspass hittades inte");
            }
            
            // Uppdatera fält utan tidsvalidering (tillfälligt)
            existingSession.Title = updatedSession.Title;
            existingSession.Description = updatedSession.Description;
            existingSession.StartTime = updatedSession.StartTime;
            existingSession.EndTime = updatedSession.EndTime;
            existingSession.MaxParticipants = updatedSession.MaxParticipants;
            
            return await _sessionRepository.UpdateSessionAsync(existingSession);
        }
        
        public async Task<bool> DeleteSessionAsync(int sessionId, int trainerId)
        {
            var session = await _sessionRepository.GetSessionByIdAsync(sessionId);
            if (session == null) return false;
            
            // Auktorisering
            if (session.TrainerId != trainerId)
            {
                throw new UnauthorizedAccessException("Du kan endast radera dina egna träningspass");
            }
            
            return await _sessionRepository.DeleteSessionAsync(sessionId);
        }
        
        public async Task<bool> CanUserBookSessionAsync(int sessionId, int userId)
        {
            var session = await _sessionRepository.GetSessionByIdAsync(sessionId);
            if (session == null) return false;
            
            // Kolla lediga platser
            var availableSpots = await GetAvailableSpotsAsync(sessionId);
            if (availableSpots <= 0) return false;
            
            // Kolla om användaren redan bokat
            var userAlreadyBooked = session.Bookings.Any(b => b.MemberId == userId && b.IsActive);
            if (userAlreadyBooked) return false;
            
            // Tillfälligt: ingen tidsvalidering
            return true;
        }
        
        public async Task<int> GetAvailableSpotsAsync(int sessionId)
        {
            return await _sessionRepository.GetAvailableSpotsAsync(sessionId);
        }
    }
}