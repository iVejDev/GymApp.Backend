using Microsoft.AspNetCore.Mvc;
using GymApp.Backend.Models;
using GymApp.Backend.Services;

namespace GymApp.Backend.Controllers
{
    [ApiController] // Markerar att detta är en API-controller
    [Route("api/[controller]")] // URL blir /api/users
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService; // Service injiceras via DI
        
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }
        
        // GET /api/users/members
        [HttpGet("members")]
        public async Task<ActionResult<IEnumerable<User>>> GetMembers()
        {
            try
            {
                var members = await _userService.GetAllMembersAsync();
                return Ok(members); // Returnerar 200 OK med data
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Något gick fel", error = ex.Message });
            }
        }
        
        // GET /api/users/trainers
        [HttpGet("trainers")]
        public async Task<ActionResult<IEnumerable<User>>> GetTrainers()
        {
            try
            {
                var trainers = await _userService.GetAllTrainersAsync();
                return Ok(trainers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Något gick fel", error = ex.Message });
            }
        }
        
        // GET /api/users/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(id);
                if (user == null)
                {
                    return NotFound(new { message = "Användare hittades inte" }); // 404
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Något gick fel", error = ex.Message });
            }
        }
        
        // POST /api/users/register-member
        [HttpPost("register-member")]
        public async Task<ActionResult<User>> RegisterMember([FromBody] RegisterUserRequest request)
        {
            try
            {
                var user = new User
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Email = request.Email
                };
                
                var createdUser = await _userService.CreateMemberAsync(user, request.Password);
                return CreatedAtAction(nameof(GetUser), new { id = createdUser.Id }, createdUser);
                // Returnerar 201 Created med location header
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Kunde inte skapa medlem", error = ex.Message });
            }
        }
        
        // POST /api/users/register-trainer
        [HttpPost("register-trainer")]
        public async Task<ActionResult<User>> RegisterTrainer([FromBody] RegisterUserRequest request)
        {
            try
            {
                var user = new User
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Email = request.Email
                };
                
                var createdUser = await _userService.CreateTrainerAsync(user, request.Password);
                return CreatedAtAction(nameof(GetUser), new { id = createdUser.Id }, createdUser);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Kunde inte skapa tränare", error = ex.Message });
            }
        }
    }
    
    // DTO (Data Transfer Object) för registrering
    public class RegisterUserRequest
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}