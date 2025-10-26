using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkTrackAPI.Data;
using WorkTrackAPI.Dtos;
using WorkTrackAPI.Models;
using AutoMapper;

namespace WorkTrackAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UtilisateurController : ControllerBase
    {
        private readonly WorkTrackContext _context;
        private readonly IMapper _mapper;

        public UtilisateurController(WorkTrackContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // 🔹 GET: api/utilisateur
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<UtilisateurReadDto>>> GetAll()
        {
            var utilisateurs = await _context.Utilisateurs.ToListAsync();
            var result = _mapper.Map<IEnumerable<UtilisateurReadDto>>(utilisateurs);
            return Ok(result);
        }

        // 🔹 GET: api/utilisateur/{id}
        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<UtilisateurReadDto>> GetById(int id)
        {
            var utilisateur = await _context.Utilisateurs.FindAsync(id);
            if (utilisateur == null)
                return NotFound($"Utilisateur avec l'ID {id} introuvable.");

            var result = _mapper.Map<UtilisateurReadDto>(utilisateur);
            return Ok(result);
        }

        // 🔹 POST: api/utilisateur
        [HttpPost]
        [Authorize(Roles = "Administrateur")]
        public async Task<ActionResult<UtilisateurReadDto>> Create([FromBody] UtilisateurDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var utilisateur = _mapper.Map<Utilisateur>(dto);
            _context.Utilisateurs.Add(utilisateur);
            await _context.SaveChangesAsync();

            var result = _mapper.Map<UtilisateurReadDto>(utilisateur);
            return CreatedAtAction(nameof(GetById), new { id = utilisateur.Id }, result);
        }

        // 🔹 PUT: api/utilisateur/{id}
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] UtilisateurDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var utilisateur = await _context.Utilisateurs.FindAsync(id);
            if (utilisateur == null)
                return NotFound($"Impossible de modifier : utilisateur avec l'ID {id} introuvable.");

            _mapper.Map(dto, utilisateur);
            await _context.SaveChangesAsync();

            return Ok($"Utilisateur {id} mis à jour avec succès.");
        }

        // 🔹 DELETE: api/utilisateur/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrateur")]
        public async Task<IActionResult> Delete(int id)
        {
            var utilisateur = await _context.Utilisateurs.FindAsync(id);
            if (utilisateur == null)
                return NotFound($"Suppression impossible : utilisateur avec l'ID {id} introuvable.");

            _context.Utilisateurs.Remove(utilisateur);
            await _context.SaveChangesAsync();

            return Ok($"Utilisateur {id} supprimé avec succès.");
        }
    }
}
