using Microsoft.AspNetCore.Mvc;
using WorkTrackAPI.Models;
using WorkTrackAPI.Dtos;
using WorkTrackAPI.Data;
using AutoMapper;

namespace WorkTrackAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PresencesController : ControllerBase
    {
        private readonly WorkTrackContext _context;
        private readonly IMapper _mapper;

        public PresencesController(WorkTrackContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/Presences
        [HttpGet]
        public IActionResult GetPresences()
        {
            var presences = _context.Presences.ToList();
            var presencesDto = _mapper.Map<List<PresenceDto>>(presences);
            return Ok(presencesDto);
        }

        // GET: api/Presences/5
        [HttpGet("{id}")]
        public IActionResult GetPresence(int id)
        {
            var presence = _context.Presences.Find(id);
            if (presence == null) return NotFound();

            var presenceDto = _mapper.Map<PresenceDto>(presence);
            return Ok(presenceDto);
        }

        // POST: api/Presences
        [HttpPost]
        public IActionResult CreatePresence(PresenceDto presenceDto)
        {
            var presence = _mapper.Map<Presence>(presenceDto);
            _context.Presences.Add(presence);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetPresence), new { id = presence.Id }, presenceDto);
        }

        // PUT: api/Presences/5
        [HttpPut("{id}")]
        public IActionResult UpdatePresence(int id, PresenceDto presenceDto)
        {
            var presence = _context.Presences.Find(id);
            if (presence == null) return NotFound();

            _mapper.Map(presenceDto, presence);
            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api/Presences/5
        [HttpDelete("{id}")]
        public IActionResult DeletePresence(int id)
        {
            var presence = _context.Presences.Find(id);
            if (presence == null) return NotFound();

            _context.Presences.Remove(presence);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
