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
    public class ResponsablesPedagogiquesController : ControllerBase
    {
        private readonly WorkTrackContext _context;
        private readonly IMapper _mapper;

        public ResponsablesPedagogiquesController(WorkTrackContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResponsablePedagogiqueDto>>> GetResponsables()
        {
            var responsables = await _context.ResponsablesPedagogiques
                .Include(r => r.FilieresGerees)
                .ToListAsync();

            return Ok(_mapper.Map<IEnumerable<ResponsablePedagogiqueDto>>(responsables));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponsablePedagogiqueDto>> GetResponsable(int id)
        {
            var responsable = await _context.ResponsablesPedagogiques
                .Include(r => r.FilieresGerees)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (responsable == null) return NotFound();

            return Ok(_mapper.Map<ResponsablePedagogiqueDto>(responsable));
        }

        [HttpPost]
        public async Task<ActionResult<ResponsablePedagogiqueDto>> CreateResponsable(ResponsablePedagogiqueDto dto)
        {
            var responsable = _mapper.Map<ResponsablePedagogique>(dto);
            _context.ResponsablesPedagogiques.Add(responsable);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetResponsable), new { id = responsable.Id }, _mapper.Map<ResponsablePedagogiqueDto>(responsable));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateResponsable(int id, ResponsablePedagogiqueDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var responsable = await _context.ResponsablesPedagogiques.FindAsync(id);
            if (responsable == null) return NotFound();

            _mapper.Map(dto, responsable);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteResponsable(int id)
        {
            var responsable = await _context.ResponsablesPedagogiques.FindAsync(id);
            if (responsable == null) return NotFound();

            _context.ResponsablesPedagogiques.Remove(responsable);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
