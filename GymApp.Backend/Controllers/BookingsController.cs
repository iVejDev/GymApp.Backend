using Microsoft.AspNetCore.Mvc;
using GymApp.Backend.Models;
using GymApp.Backend.Services;

namespace GymApp.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // URL blir /api/bookings
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        
        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }
        
        // POST /api/bookings
        [HttpPost]
        public async Task<ActionResult<Booking>> BookSession([FromBody] CreateBookingRequest request)
        {
            try
            {
                var booking = await _bookingService.BookSessionAsync(request.MemberId, request.SessionId);
                return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, booking);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message }); // 409 Conflict för business rule violations
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kunde inte skapa bokning", error = ex.Message });
            }
        }
        
        // GET /api/bookings/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Booking>> GetBooking(int id)
        {
            try
            {
                var bookings = await _bookingService.GetMemberBookingsAsync(id); // Tillfällig workaround
                var booking = bookings.FirstOrDefault(b => b.Id == id);
                
                if (booking == null)
                {
                    return NotFound(new { message = "Bokning hittades inte" });
                }
                return Ok(booking);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kunde inte hämta bokning", error = ex.Message });
            }
        }
        
        // GET /api/bookings/member/{memberId}
        [HttpGet("member/{memberId}")]
        public async Task<ActionResult<IEnumerable<Booking>>> GetMemberBookings(int memberId)
        {
            try
            {
                var bookings = await _bookingService.GetMemberBookingsAsync(memberId);
                return Ok(bookings);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kunde inte hämta medlemmens bokningar", error = ex.Message });
            }
        }
        
        // GET /api/bookings/member/{memberId}/upcoming
        [HttpGet("member/{memberId}/upcoming")]
        public async Task<ActionResult<IEnumerable<Booking>>> GetUpcomingBookings(int memberId)
        {
            try
            {
                var bookings = await _bookingService.GetUpcomingBookingsAsync(memberId);
                return Ok(bookings);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kunde inte hämta kommande bokningar", error = ex.Message });
            }
        }
        
        // GET /api/bookings/session/{sessionId}
        [HttpGet("session/{sessionId}")]
        public async Task<ActionResult<IEnumerable<Booking>>> GetSessionBookings(int sessionId)
        {
            try
            {
                var bookings = await _bookingService.GetSessionBookingsAsync(sessionId);
                return Ok(bookings);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kunde inte hämta passets bokningar", error = ex.Message });
            }
        }
        
        // DELETE /api/bookings/{bookingId}/member/{memberId}
        [HttpDelete("{bookingId}/member/{memberId}")]
        public async Task<ActionResult> CancelBooking(int bookingId, int memberId)
        {
            try
            {
                var success = await _bookingService.CancelBookingAsync(bookingId, memberId);
                if (!success)
                {
                    return NotFound(new { message = "Bokning hittades inte" });
                }
                return NoContent(); // 204 No Content
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kunde inte avboka", error = ex.Message });
            }
        }
        
        // GET /api/bookings/can-book/{memberId}/{sessionId}
        [HttpGet("can-book/{memberId}/{sessionId}")]
        public async Task<ActionResult<bool>> CanMemberBook(int memberId, int sessionId)
        {
            try
            {
                var canBook = await _bookingService.CanMemberBookAsync(memberId, sessionId);
                return Ok(new { canBook = canBook, memberId = memberId, sessionId = sessionId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kunde inte kontrollera bokningsrättigheter", error = ex.Message });
            }
        }
    }
    
    // DTO för bokning
    public class CreateBookingRequest
    {
        public int MemberId { get; set; }
        public int SessionId { get; set; }
    }
}