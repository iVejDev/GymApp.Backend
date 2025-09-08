using GymApp.Backend.Models;

namespace GymApp.Backend.Repositories
{
    public interface IBookingRepository
    {
        Task<IEnumerable<Booking>> GetBookingsByMemberAsync(int memberId); // Medlemmens alla bokningar
        Task<IEnumerable<Booking>> GetBookingsBySessionAsync(int sessionId); // Alla bokningar för ett pass
        Task<Booking?> GetBookingByIdAsync(int id);
        Task<Booking?> GetBookingAsync(int memberId, int sessionId); // Specifik bokning
        Task<Booking> CreateBookingAsync(Booking booking);
        Task<bool> CancelBookingAsync(int bookingId, int memberId); // Endast medlemmen kan avboka
        Task<IEnumerable<Booking>> GetUpcomingBookingsAsync(int memberId); // Framtida bokningar
    }
}