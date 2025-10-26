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
    public class FilieresController : ControllerBase
    {
        private readonly WorkTrackContext _context;
        private readonly IMapper _mapper;

        public FilieresController(WorkTrackContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FiliereDto>>> GetFilieres()
        {
            var filieres = await _context.Filieres.ToListAsync();
            return Ok(_mapper.Map<IEnumerable<FiliereDto>>(filieres));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FiliereDto>> GetFiliere(int id)
        {
            var filiere = await _context.Filieres.FindAsync(id);
            if (filiere == null) return NotFound();
            return Ok(_mapper.Map<FiliereDto>(filiere));
        }

        [HttpPost]
        public async Task<ActionResult<FiliereDto>> CreateFiliere(FiliereDto dto)
        {
            var filiere = _mapper.Map<Filiere>(dto);
            _context.Filieres.Add(filiere);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetFiliere), new { id = filiere.Id }, _mapper.Map<FiliereDto>(filiere));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFiliere(int id, FiliereDto dto)
        {
            if (id != dto.Id) return BadRequest();
            var filiere = _mapper.Map<Filiere>(dto);
            _context.Entry(filiere).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFiliere(int id)
        {
            var filiere = await _context.Filieres.FindAsync(id);
            if (filiere == null) return NotFound();
            _context.Filieres.Remove(filiere);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
