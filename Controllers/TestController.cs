using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkTrackAPI.Data;
using WorkTrackAPI.Models;
using System.Linq;

namespace WorkTrackAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly WorkTrackContext _context;

        public TestController(WorkTrackContext context)
        {
            _context = context;
        }

        [AllowAnonymous]
        [HttpGet("public")]
        public IActionResult Public()
        {
            return Ok("Ceci est une route publique accessible sans authentification.");
        }

        [Authorize(Roles = "Parent")]
        [HttpGet("secret-parent")]
        public IActionResult SecretParent()
        {
            return Ok("Bienvenue Parent ! Vous avez accès à cette ressource protégée.");
        }

        [Authorize(Roles = "Administration")]
        [HttpGet("secret-admin")]
        public IActionResult SecretAdmin()
        {
            return Ok("Bienvenue Administration ! Vous avez accès à cette ressource protégée.");
        }

        [Authorize]
        [HttpGet("donnees")]
        public IActionResult GetDonnees()
        {
            var donnees = _context.Donnees.ToList();
            return Ok(donnees);
        }

        [Authorize]
        [HttpPost("donnees")]
        public IActionResult AjouterDonnee([FromBody] string valeur)
        {
            var donnee = new Donnee { Valeur = valeur };
            _context.Donnees.Add(donnee);
            _context.SaveChanges();
            return Ok($"Ajouté : {valeur}");
        }

        [Authorize]
        [HttpPut("donnees/{id}")]
        public IActionResult ModifierDonnee(int id, [FromBody] string nouvelleValeur)
        {
            var donnee = _context.Donnees.Find(id);
            if (donnee == null)
                return NotFound("Donnée introuvable.");

            donnee.Valeur = nouvelleValeur;
            _context.SaveChanges();
            return Ok($"Modifié : {nouvelleValeur}");
        }

        [Authorize]
        [HttpDelete("donnees/{id}")]
        public IActionResult SupprimerDonnee(int id)
        {
            var donnee = _context.Donnees.Find(id);
            if (donnee == null)
                return NotFound("Donnée introuvable.");

            _context.Donnees.Remove(donnee);
            _context.SaveChanges();
            return Ok($"Supprimé : {donnee.Valeur}");
        }
    }
}
