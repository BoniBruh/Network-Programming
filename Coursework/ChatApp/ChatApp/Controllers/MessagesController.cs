using ChatApp.Data;
using ChatApp.Dtos;
using ChatApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Controllers
{
    [ApiController]
    [Route("api/messages")]
    public class MessagesController : ControllerBase
    {
        private readonly ChatContext _context;

        public MessagesController(ChatContext context)
        {
            _context = context;
        }


        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var messages = await _context.Messages
                .Include(m => m.User)
                .OrderBy(m => m.CreatedOn)
                .Select(m => new
                {
                    m.Id,
                    m.Content,
                    m.CreatedOn,
                    UserId = m.UserId,
                    UserName = m.User.UserName,
                    UserProfilePictureUrl = m.User.ProfilePictureUrl
                })
                .ToListAsync();

            return Ok(messages);
        }


        [HttpPost("create")]
        public async Task<IActionResult> Create(CreateMessageDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null)
                return BadRequest("Invalid user.");

            var message = new Message
            {
                Content = dto.Content,
                UserId = dto.UserId
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message.Id,
                message.Content,
                message.CreatedOn,
                message.UserId
            });
        }


        [HttpPut("edit/{id:guid}")]
        public async Task<IActionResult> Edit(Guid id, EditMessageDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var message = await _context.Messages.FindAsync(id);
            if (message == null)
                return NotFound();

            message.Content = dto.Content;
            await _context.SaveChangesAsync();

            return Ok(message);
        }


        [HttpDelete("delete/{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var message = await _context.Messages.FindAsync(id);
            if (message == null)
                return NotFound();

            _context.Messages.Remove(message);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
