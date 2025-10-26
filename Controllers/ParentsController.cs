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
    public class ParentsController : ControllerBase
    {
        private readonly WorkTrackContext _context;
        private readonly IMapper _mapper;

        public ParentsController(WorkTrackContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ParentDto>>> GetParents()
        {
            var parents = await _context.Parents.Include(p => p.Enfants).ToListAsync();
            return Ok(_mapper.Map<IEnumerable<ParentDto>>(parents));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ParentDto>> GetParent(int id)
        {
            var parent = await _context.Parents.Include(p => p.Enfants).FirstOrDefaultAsync(p => p.Id == id);
            if (parent == null) return NotFound();
            return Ok(_mapper.Map<ParentDto>(parent));
        }

        [HttpPost]
        public async Task<ActionResult<ParentDto>> CreateParent(ParentDto dto)
        {
            var parent = _mapper.Map<Parent>(dto);
            _context.Parents.Add(parent);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetParent), new { id = parent.Id }, _mapper.Map<ParentDto>(parent));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateParent(int id, ParentDto dto)
        {
            if (id != dto.Id) return BadRequest();
            var parent = _mapper.Map<Parent>(dto);
            _context.Entry(parent).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteParent(int id)
        {
            var parent = await _context.Parents.FindAsync(id);
            if (parent == null) return NotFound();
            _context.Parents.Remove(parent);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
