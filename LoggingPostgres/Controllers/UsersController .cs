using LoggingPostgres.Data;
using LoggingPostgres.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoggingPostgres.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;

        public UsersController(UserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Adds a new user and logs the action into PostgreSQL.
        /// </summary>
        [HttpPost("add")]
        public async Task<IActionResult> AddUser([FromBody] User user)
        {
            if (user == null)
                return BadRequest("User data is required.");

            try
            {
                await _userService.AddUserAsync(user);
                return Ok(new
                {
                    message = $"User '{user.name}' added successfully and logged."
                });
            }
            catch (Exception ex)
            {
                // You can also log this error into Postgres as a failed event if needed
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
