using HSServer.Services;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace HSServer.Controllers
{
    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
    public class UpdateUserWorkboardBackgroundRequest
    {
        public int UserId { get; set; }
        public string BackgroundColor { get; set; }
    }
    public class CreateGroupRequest
    {
        public string Name {get; set; }
        public int AdminUserId { get;set; }
        public string Usernames { get; set; }
    }

    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly IUserService _userService;

        public UserController(ILogger<UserController> logger, IUserService userService)
        {
            _logger = logger;
            _userService = userService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Authorize([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest();

            int userId = await _userService.Authorize(request.Username, request.Password);

            if (userId == 0) return NoContent();
            return Ok(new { UserID = userId });
        }

        [HttpGet("getUserProps")]
        public async Task<IActionResult> GetUserProps([FromQuery] int userId)
        {
            if (userId < 1) return BadRequest();

            var userProps = await _userService.GetUserProps(userId);

            if (userProps == null) return BadRequest();
            return Ok(new {Username = userProps["Username"], Gen = userProps["Gen"], BackgroundColor = userProps["BackgroundColor"] });
        }

        [HttpPost("updateUserWorkboardBackground")]
        public async Task<IActionResult> UpdateUserWorkboardBackground([FromBody] UpdateUserWorkboardBackgroundRequest body)
        {
            var result = await _userService.UpdateUserWorkboardBackground(body);

            if (result is false) return BadRequest();
            return Ok();
        }
        [HttpGet("getUserUsernames")]
        public async Task<IActionResult> GetUserUsernames([FromQuery] int userId)
        {
            if (userId < 1) return BadRequest();

            var users = await _userService.GetUsersUsername(userId);

            if (users is null) return NoContent();
            return Ok(new {Usernames = users});
        }
        [HttpPost("createGroup")]
        public async Task<IActionResult> UpdateUserMonthReportBudget([FromBody] CreateGroupRequest body)
        {
            await _userService.CreateGroup(body.Name, body.AdminUserId, body.Usernames);

            return Ok();
        }
    }
}
