using GymApp.Backend.Models;

namespace GymApp.Backend.Services
{
    public interface IBookingService
    {
        Task<Booking> BookSessionAsync(int memberId, int sessionId);
        Task<bool> CancelBookingAsync(int bookingId, int memberId);
        Task<IEnumerable<Booking>> GetMemberBookingsAsync(int memberId);
        Task<IEnumerable<Booking>> GetUpcomingBookingsAsync(int memberId);
        Task<IEnumerable<Booking>> GetSessionBookingsAsync(int sessionId); // För tränare
        Task<bool> CanMemberBookAsync(int memberId, int sessionId);
    }
}