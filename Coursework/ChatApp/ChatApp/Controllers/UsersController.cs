using ChatApp.Data;
using ChatApp.Dtos;
using ChatApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly ChatContext _context;

        public UsersController(ChatContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var existing = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == dto.UserName);

            if (existing != null)
                return BadRequest("Username already exists.");

            var user = new User
            {
                UserName = dto.UserName,
                Password = dto.Password,
                ProfilePictureUrl = dto.ProfilePictureUrl
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                user.Id,
                user.UserName,
                user.ProfilePictureUrl,
                user.CreatedOn
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == dto.UserName && u.Password == dto.Password);

            if (user == null)
                return Unauthorized("Invalid username or password.");

            return Ok(new
            {
                user.Id,
                user.UserName,
                user.ProfilePictureUrl
            });
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .OrderBy(u => u.UserName)
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.ProfilePictureUrl,
                    u.CreatedOn
                })
                .ToListAsync();

            return Ok(users);
        }
    }
}
