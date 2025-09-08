using GymApp.Backend.Models;
using GymApp.Backend.Repositories;

namespace GymApp.Backend.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly ITrainingSessionRepository _sessionRepository;
        private readonly IUserRepository _userRepository;
        
        public BookingService(
            IBookingRepository bookingRepository, 
            ITrainingSessionRepository sessionRepository,
            IUserRepository userRepository)
        {
            _bookingRepository = bookingRepository;
            _sessionRepository = sessionRepository;
            _userRepository = userRepository;
        }
        
        public async Task<Booking> BookSessionAsync(int memberId, int sessionId)
        {
            // 1. Validera att användaren är medlem
            var member = await _userRepository.GetUserByIdAsync(memberId);
            if (member == null || member.Role != "Member")
            {
                throw new UnauthorizedAccessException("Endast medlemmar kan boka träningspass");
            }
            
            // 2. Validera att träningspasset existerar
            var session = await _sessionRepository.GetSessionByIdAsync(sessionId);
            if (session == null || !session.IsActive)
            {
                throw new ArgumentException("Träningspass hittades inte eller är inaktivt");
            }
            
            // 3. Kolla om medlemmen redan bokat detta pass
            var existingBooking = await _bookingRepository.GetBookingAsync(memberId, sessionId);
            if (existingBooking != null)
            {
                throw new InvalidOperationException("Du har redan bokat detta träningspass");
            }
            
            // 4. Kolla lediga platser
            var availableSpots = await _sessionRepository.GetAvailableSpotsAsync(sessionId);
            if (availableSpots <= 0)
            {
                throw new InvalidOperationException("Inga lediga platser kvar för detta träningspass");
            }
            
            // 5. Skapa bokningen
            var booking = new Booking
            {
                MemberId = memberId,
                TrainingSessionId = sessionId,
                BookedAt = DateTime.UtcNow,
                IsActive = true
            };
            
            return await _bookingRepository.CreateBookingAsync(booking);
        }
        
        public async Task<bool> CancelBookingAsync(int bookingId, int memberId)
        {
            // Validera att bokningen tillhör medlemmen
            var booking = await _bookingRepository.GetBookingByIdAsync(bookingId);
            if (booking == null)
            {
                throw new ArgumentException("Bokning hittades inte");
            }
            
            if (booking.MemberId != memberId)
            {
                throw new UnauthorizedAccessException("Du kan endast avboka dina egna bokningar");
            }
            
            // Tillåt avbokning (vi kan lägga till tidsrestriktioner senare)
            return await _bookingRepository.CancelBookingAsync(bookingId, memberId);
        }
        
        public async Task<IEnumerable<Booking>> GetMemberBookingsAsync(int memberId)
        {
            // Validera att användaren existerar
            var member = await _userRepository.GetUserByIdAsync(memberId);
            if (member == null)
            {
                throw new ArgumentException("Medlem hittades inte");
            }
            
            return await _bookingRepository.GetBookingsByMemberAsync(memberId);
        }
        
        public async Task<IEnumerable<Booking>> GetUpcomingBookingsAsync(int memberId)
        {
            var member = await _userRepository.GetUserByIdAsync(memberId);
            if (member == null)
            {
                throw new ArgumentException("Medlem hittades inte");
            }
            
            return await _bookingRepository.GetUpcomingBookingsAsync(memberId);
        }
        
        public async Task<IEnumerable<Booking>> GetSessionBookingsAsync(int sessionId)
        {
            // Validera att träningspasset existerar
            var session = await _sessionRepository.GetSessionByIdAsync(sessionId);
            if (session == null)
            {
                throw new ArgumentException("Träningspass hittades inte");
            }
            
            return await _bookingRepository.GetBookingsBySessionAsync(sessionId);
        }
        
        public async Task<bool> CanMemberBookAsync(int memberId, int sessionId)
        {
            try
            {
                // Använd samma logik som BookSessionAsync men utan att faktiskt boka
                var member = await _userRepository.GetUserByIdAsync(memberId);
                if (member == null || member.Role != "Member") return false;
                
                var session = await _sessionRepository.GetSessionByIdAsync(sessionId);
                if (session == null || !session.IsActive) return false;
                
                var existingBooking = await _bookingRepository.GetBookingAsync(memberId, sessionId);
                if (existingBooking != null) return false;
                
                var availableSpots = await _sessionRepository.GetAvailableSpotsAsync(sessionId);
                if (availableSpots <= 0) return false;
                
                return true;
            }
            catch
            {
                return false; // Om något går fel, returnera false
            }
        }
    }
}