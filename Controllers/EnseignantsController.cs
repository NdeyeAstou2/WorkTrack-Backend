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
    public class EnseignantsController : ControllerBase
    {
        private readonly WorkTrackContext _context;
        private readonly IMapper _mapper;

        public EnseignantsController(WorkTrackContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EnseignantDto>>> GetEnseignants()
        {
            var enseignants = await _context.Enseignants.Include(e => e.Seances).ToListAsync();
            return Ok(_mapper.Map<IEnumerable<EnseignantDto>>(enseignants));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EnseignantDto>> GetEnseignant(int id)
        {
            var enseignant = await _context.Enseignants.Include(e => e.Seances).FirstOrDefaultAsync(e => e.Id == id);
            if (enseignant == null) return NotFound();
            return Ok(_mapper.Map<EnseignantDto>(enseignant));
        }

        [HttpPost]
        public async Task<ActionResult<EnseignantDto>> CreateEnseignant(EnseignantDto dto)
        {
            var enseignant = _mapper.Map<Enseignant>(dto);
            _context.Enseignants.Add(enseignant);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetEnseignant), new { id = enseignant.Id }, _mapper.Map<EnseignantDto>(enseignant));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEnseignant(int id, EnseignantDto dto)
        {
            if (id != dto.Id) return BadRequest();
            var enseignant = _mapper.Map<Enseignant>(dto);
            _context.Entry(enseignant).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnseignant(int id)
        {
            var enseignant = await _context.Enseignants.FindAsync(id);
            if (enseignant == null) return NotFound();
            _context.Enseignants.Remove(enseignant);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
