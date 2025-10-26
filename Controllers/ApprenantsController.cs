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
    public class ApprenantsController : ControllerBase
    {
        private readonly WorkTrackContext _context;
        private readonly IMapper _mapper;

        public ApprenantsController(WorkTrackContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ApprenantDto>>> GetApprenants()
        {
            var apprenants = await _context.Apprenants
                .Include(a => a.Filiere)
                .ToListAsync();

            return Ok(_mapper.Map<IEnumerable<ApprenantDto>>(apprenants));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApprenantDto>> GetApprenant(int id)
        {
            var apprenant = await _context.Apprenants
                .Include(a => a.Filiere)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (apprenant == null) return NotFound();

            return Ok(_mapper.Map<ApprenantDto>(apprenant));
        }

        [HttpPost]
        public async Task<ActionResult<ApprenantDto>> CreateApprenant(ApprenantDto dto)
        {
            var apprenant = _mapper.Map<Apprenant>(dto);
            _context.Apprenants.Add(apprenant);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetApprenant), new { id = apprenant.Id }, _mapper.Map<ApprenantDto>(apprenant));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateApprenant(int id, ApprenantDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var apprenant = await _context.Apprenants.FindAsync(id);
            if (apprenant == null) return NotFound();

            _mapper.Map(dto, apprenant);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteApprenant(int id)
        {
            var apprenant = await _context.Apprenants.FindAsync(id);
            if (apprenant == null) return NotFound();

            _context.Apprenants.Remove(apprenant);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
