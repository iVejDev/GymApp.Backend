using Microsoft.EntityFrameworkCore;
using GymApp.Backend.Data;
using GymApp.Backend.Models;

namespace GymApp.Backend.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly GymDbContext _context;
        
        public BookingRepository(GymDbContext context)
        {
            _context = context;
        }
        
        public async Task<IEnumerable<Booking>> GetBookingsByMemberAsync(int memberId)
        {
            return await _context.Bookings
                .Include(b => b.TrainingSession) // Inkludera passinformation
                    .ThenInclude(ts => ts.Trainer) // Inkludera tränarinfo
                .Include(b => b.Member)
                .Where(b => b.MemberId == memberId && b.IsActive)
                .OrderBy(b => b.TrainingSession.StartTime) // Sortera efter starttid
                .ToListAsync();
        }
        
        public async Task<IEnumerable<Booking>> GetBookingsBySessionAsync(int sessionId)
        {
            return await _context.Bookings
                .Include(b => b.Member) // Inkludera medlemsinformation
                .Include(b => b.TrainingSession)
                .Where(b => b.TrainingSessionId == sessionId && b.IsActive)
                .OrderBy(b => b.BookedAt) // Först till kvarn-principen
                .ToListAsync();
        }
        
        public async Task<Booking?> GetBookingByIdAsync(int id)
        {
            return await _context.Bookings
                .Include(b => b.Member)
                .Include(b => b.TrainingSession)
                    .ThenInclude(ts => ts.Trainer)
                .FirstOrDefaultAsync(b => b.Id == id && b.IsActive);
        }
        
        public async Task<Booking?> GetBookingAsync(int memberId, int sessionId)
        {
            return await _context.Bookings
                .Include(b => b.Member)
                .Include(b => b.TrainingSession)
                .FirstOrDefaultAsync(b => b.MemberId == memberId && 
                                        b.TrainingSessionId == sessionId && 
                                        b.IsActive);
        }
        
        public async Task<Booking> CreateBookingAsync(Booking booking)
        {
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            
            // Returnera med all relaterad data
            return await GetBookingByIdAsync(booking.Id) ?? booking;
        }
        
        public async Task<bool> CancelBookingAsync(int bookingId, int memberId)
        {
            var booking = await GetBookingByIdAsync(bookingId);
            if (booking == null || booking.MemberId != memberId) return false;
            
            booking.IsActive = false; // Soft delete
            await _context.SaveChangesAsync();
            return true;
        }
        
        public async Task<IEnumerable<Booking>> GetUpcomingBookingsAsync(int memberId)
        {
            var now = DateTime.UtcNow;
            return await _context.Bookings
                .Include(b => b.TrainingSession)
                    .ThenInclude(ts => ts.Trainer)
                .Include(b => b.Member)
                .Where(b => b.MemberId == memberId && 
                           b.IsActive && 
                           b.TrainingSession.StartTime > now) // Endast framtida pass
                .OrderBy(b => b.TrainingSession.StartTime)
                .ToListAsync();
        }
    }
}