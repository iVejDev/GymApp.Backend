using Microsoft.AspNetCore.Mvc;
using GymApp.Backend.Models;
using GymApp.Backend.Services;
using System.ComponentModel.DataAnnotations; // Lägg till denna för validering

namespace GymApp.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrainingSessionsController : ControllerBase
    {
        private readonly ITrainingSessionService _sessionService;
        
        public TrainingSessionsController(ITrainingSessionService sessionService)
        {
            _sessionService = sessionService;
        }
        
        // Resten av controller-koden är samma som tidigare...
        // (kopierar inte hela för att spara plats)
        
        [HttpGet("upcoming")]
        public async Task<ActionResult<IEnumerable<TrainingSession>>> GetUpcomingSessions()
        {
            try
            {
                var sessions = await _sessionService.GetUpcomingSessionsAsync();
                return Ok(sessions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kunde inte hämta träningspass", error = ex.Message });
            }
        }
        
        // ... fortsätt med resten av metoderna
    }
    
    // DTOs (Data Transfer Objects)
    public class CreateSessionRequest
    {
        [Required(ErrorMessage = "Titel krävs")]
        [StringLength(200, ErrorMessage = "Titel kan max vara 200 tecken")]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(1000, ErrorMessage = "Beskrivning kan max vara 1000 tecken")]
        public string Description { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Starttid krävs")]
        public DateTime StartTime { get; set; }
        
        [Required(ErrorMessage = "Sluttid krävs")]
        public DateTime EndTime { get; set; }
        
        [Required(ErrorMessage = "Max antal deltagare krävs")]
        [Range(1, 100, ErrorMessage = "Max deltagare måste vara mellan 1 och 100")]
        public int MaxParticipants { get; set; }
        
        [Required(ErrorMessage = "Tränar-ID krävs")]
        public int TrainerId { get; set; }
    }
    
    public class UpdateSessionRequest
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public DateTime StartTime { get; set; }
        
        [Required]
        public DateTime EndTime { get; set; }
        
        [Required]
        [Range(1, 100)]
        public int MaxParticipants { get; set; }
    }
}