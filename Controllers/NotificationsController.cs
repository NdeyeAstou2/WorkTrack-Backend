using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkTrackAPI.Data;
using WorkTrackAPI.Models;
using WorkTrackAPI.Dtos;

namespace WorkTrackAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly WorkTrackContext _context;
        private readonly IMapper _mapper;

        public NotificationsController(WorkTrackContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<NotificationDto>>> GetNotifications()
        {
            var notifications = await _context.Notifications.Include(n => n.Utilisateur).ToListAsync();
            return Ok(_mapper.Map<IEnumerable<NotificationDto>>(notifications));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<NotificationDto>> GetNotification(int id)
        {
            var notification = await _context.Notifications.Include(n => n.Utilisateur).FirstOrDefaultAsync(n => n.Id == id);
            if (notification == null) return NotFound();
            return Ok(_mapper.Map<NotificationDto>(notification));
        }

        [HttpPost]
        public async Task<ActionResult<NotificationDto>> CreateNotification(NotificationDto dto)
        {
            var notification = _mapper.Map<Notification>(dto);
            notification.DateEnvoi = DateTime.UtcNow;
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetNotification), new { id = notification.Id }, _mapper.Map<NotificationDto>(notification));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNotification(int id, NotificationDto dto)
        {
            if (id != dto.Id) return BadRequest();
            var notification = _mapper.Map<Notification>(dto);
            _context.Entry(notification).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null) return NotFound();
            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
