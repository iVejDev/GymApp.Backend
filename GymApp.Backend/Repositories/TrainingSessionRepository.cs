using Microsoft.EntityFrameworkCore;
using GymApp.Backend.Data;
using GymApp.Backend.Models;

namespace GymApp.Backend.Repositories
{
    public class TrainingSessionRepository : ITrainingSessionRepository
    {
        private readonly GymDbContext _context;
        
        public TrainingSessionRepository(GymDbContext context)
        {
            _context = context;
        }
        
        public async Task<IEnumerable<TrainingSession>> GetAllSessionsAsync()
        {
            return await _context.TrainingSessions
                .Include(ts => ts.Trainer) 
                .Include(ts => ts.Bookings) // Ta bort Where() från Include
                .Where(ts => ts.IsActive)
                .OrderBy(ts => ts.StartTime)
                .ToListAsync();
        }
        
        public async Task<IEnumerable<TrainingSession>> GetUpcomingSessionsAsync()
        {
            var now = DateTime.UtcNow;
            return await _context.TrainingSessions
                .Include(ts => ts.Trainer)
                .Include(ts => ts.Bookings) // Ta bort Where() från Include
                .Where(ts => ts.IsActive && ts.StartTime > now)
                .OrderBy(ts => ts.StartTime)
                .ToListAsync();
        }
        
        public async Task<IEnumerable<TrainingSession>> GetSessionsByTrainerAsync(int trainerId)
        {
            return await _context.TrainingSessions
                .Include(ts => ts.Trainer)
                .Include(ts => ts.Bookings) // Ta bort Where() från Include
                    .ThenInclude(b => b.Member)
                .Where(ts => ts.TrainerId == trainerId && ts.IsActive)
                .OrderBy(ts => ts.StartTime)
                .ToListAsync();
        }
        
        public async Task<TrainingSession?> GetSessionByIdAsync(int id)
        {
            return await _context.TrainingSessions
                .Include(ts => ts.Trainer)
                .Include(ts => ts.Bookings) // Ta bort Where() från Include
                    .ThenInclude(b => b.Member)
                .FirstOrDefaultAsync(ts => ts.Id == id && ts.IsActive);
        }
        
        public async Task<TrainingSession> CreateSessionAsync(TrainingSession session)
        {
            _context.TrainingSessions.Add(session);
            await _context.SaveChangesAsync();
            
            // Ladda relaterad data innan vi returnerar
            return await GetSessionByIdAsync(session.Id) ?? session;
        }
        
        public async Task<TrainingSession> UpdateSessionAsync(TrainingSession session)
        {
            _context.TrainingSessions.Update(session);
            await _context.SaveChangesAsync();
            return session;
        }
        
        public async Task<bool> DeleteSessionAsync(int id)
        {
            var session = await GetSessionByIdAsync(id);
            if (session == null) return false;
            
            session.IsActive = false; // Soft delete
            await _context.SaveChangesAsync();
            return true;
        }
        
        public async Task<int> GetAvailableSpotsAsync(int sessionId)
        {
            var session = await GetSessionByIdAsync(sessionId);
            if (session == null) return 0;
            
            // Filtrera aktiva bokningar i minneslogiken istället för Include
            var activeBookings = session.Bookings.Where(b => b.IsActive).Count();
            return Math.Max(0, session.MaxParticipants - activeBookings);
        }
    }
}