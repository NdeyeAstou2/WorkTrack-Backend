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
    public class SeancesController : ControllerBase
    {
        private readonly WorkTrackContext _context;
        private readonly IMapper _mapper;

        public SeancesController(WorkTrackContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SeanceDto>>> GetSeances()
        {
            var seances = await _context.Seances
                .Include(s => s.Filiere)
                .Include(s => s.Enseignant)
                .ToListAsync();

            return Ok(_mapper.Map<IEnumerable<SeanceDto>>(seances));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SeanceDto>> GetSeance(int id)
        {
            var seance = await _context.Seances
                .Include(s => s.Filiere)
                .Include(s => s.Enseignant)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (seance == null) return NotFound();

            return Ok(_mapper.Map<SeanceDto>(seance));
        }

        [HttpPost]
        public async Task<ActionResult<SeanceDto>> CreateSeance(SeanceDto dto)
        {
            var seance = _mapper.Map<Seance>(dto);
            _context.Seances.Add(seance);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSeance), new { id = seance.Id }, _mapper.Map<SeanceDto>(seance));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSeance(int id, SeanceDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var seance = await _context.Seances.FindAsync(id);
            if (seance == null) return NotFound();

            _mapper.Map(dto, seance);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSeance(int id)
        {
            var seance = await _context.Seances.FindAsync(id);
            if (seance == null) return NotFound();

            _context.Seances.Remove(seance);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
