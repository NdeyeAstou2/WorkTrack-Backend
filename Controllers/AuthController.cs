using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkTrackAPI.Data;
using WorkTrackAPI.Models;
using WorkTrackAPI.Dtos;
using WorkTrackAPI.Services;
using AutoMapper;
using System.Linq;

namespace WorkTrackAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly WorkTrackContext _context;
        private readonly IMapper _mapper;
        private readonly JwtService _jwtService;

        public AuthController(WorkTrackContext context, IMapper mapper, JwtService jwtService)
        {
            _context = context;
            _mapper = mapper;
            _jwtService = jwtService;
        }

        // 🔐 POST - Authentification avec rôle
        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginWithRoleDto dto)
        {
            var utilisateur = _context.Utilisateurs.FirstOrDefault(u => u.NomUtilisateur == dto.NomUtilisateur);
            if (utilisateur == null || !BCrypt.Net.BCrypt.Verify(dto.MotDePasse, utilisateur.MotDePasseHash))
                return Unauthorized("Nom d'utilisateur ou mot de passe incorrect.");

            var roles = utilisateur.Roles.Split(',').Select(r => r.Trim()).ToList();
            if (!roles.Contains(dto.Role))
                return BadRequest("Ce rôle n'est pas associé à cet utilisateur.");

            var token = _jwtService.GenererToken(utilisateur.NomUtilisateur, dto.Role);
            return Ok(new { token });
        }

        // 🔐 GET - Liste des utilisateurs (Admin uniquement)
        [Authorize(Roles = "Administration")]
        [HttpGet("utilisateurs")]
        public IActionResult GetUtilisateurs()
        {
            var utilisateurs = _context.Utilisateurs.ToList();
            var result = _mapper.Map<IEnumerable<UtilisateurReadDto>>(utilisateurs);
            return Ok(result);
        }

        // 🔐 GET - Détails d’un utilisateur par ID
        [Authorize]
        [HttpGet("utilisateurs/{id}")]
        public IActionResult GetUtilisateur(int id)
        {
            var utilisateur = _context.Utilisateurs.Find(id);
            if (utilisateur == null)
                return NotFound("Utilisateur introuvable.");

            var result = _mapper.Map<UtilisateurReadDto>(utilisateur);
            return Ok(result);
        }

        // 🔐 PUT - Modifier un utilisateur
        [Authorize(Roles = "Administration")]
        [HttpPut("utilisateurs/{id}")]
        public IActionResult ModifierUtilisateur(int id, [FromBody] UtilisateurDto updatedDto)
        {
            var utilisateur = _context.Utilisateurs.Find(id);
            if (utilisateur == null)
                return NotFound("Utilisateur introuvable.");

            _mapper.Map(updatedDto, utilisateur);
            utilisateur.MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(updatedDto.MotDePasse);

            _context.SaveChanges();
            return Ok("Utilisateur modifié.");
        }

        // 🔐 DELETE - Supprimer un utilisateur
        [Authorize(Roles = "Administration")]
        [HttpDelete("utilisateurs/{id}")]
        public IActionResult SupprimerUtilisateur(int id)
        {
            var utilisateur = _context.Utilisateurs.Find(id);
            if (utilisateur == null)
                return NotFound("Utilisateur introuvable.");

            _context.Utilisateurs.Remove(utilisateur);
            _context.SaveChanges();
            return Ok("Utilisateur supprimé.");
        }

        // 🔐 POST - Créer un nouvel utilisateur
        [Authorize(Roles = "Administration")]
        [HttpPost("utilisateurs")]
        public IActionResult CreerUtilisateur([FromBody] UtilisateurDto dto)
        {
            // Vérifie si le nom d'utilisateur existe déjà
            if (_context.Utilisateurs.Any(u => u.NomUtilisateur == dto.NomUtilisateur))
                return BadRequest("Ce nom d'utilisateur est déjà utilisé.");

            // Crée l'utilisateur
            var utilisateur = _mapper.Map<Utilisateur>(dto);
            utilisateur.MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(dto.MotDePasse);

            _context.Utilisateurs.Add(utilisateur);
            _context.SaveChanges();

            var result = _mapper.Map<UtilisateurReadDto>(utilisateur);
            return CreatedAtAction(nameof(GetUtilisateur), new { id = utilisateur.Id }, result);
        }


    }
}
