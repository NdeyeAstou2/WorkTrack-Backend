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
    public class AdministrationsController : ControllerBase
    {
        private readonly WorkTrackContext _context;
        private readonly IMapper _mapper;

        public AdministrationsController(WorkTrackContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AdministrationDto>>> GetAdministrations()
        {
            var admins = await _context.Administrations.ToListAsync();
            return Ok(_mapper.Map<IEnumerable<AdministrationDto>>(admins));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AdministrationDto>> GetAdministration(int id)
        {
            var admin = await _context.Administrations.FindAsync(id);
            if (admin == null) return NotFound();
            return Ok(_mapper.Map<AdministrationDto>(admin));
        }

        [HttpPost]
        public async Task<ActionResult<AdministrationDto>> CreateAdministration(AdministrationDto dto)
        {
            var admin = _mapper.Map<Administration>(dto);
            _context.Administrations.Add(admin);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAdministration), new { id = admin.Id }, _mapper.Map<AdministrationDto>(admin));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAdministration(int id, AdministrationDto dto)
        {
            if (id != dto.Id) return BadRequest();
            var admin = _mapper.Map<Administration>(dto);
            _context.Entry(admin).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdministration(int id)
        {
            var admin = await _context.Administrations.FindAsync(id);
            if (admin == null) return NotFound();
            _context.Administrations.Remove(admin);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
