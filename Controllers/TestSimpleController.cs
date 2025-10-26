using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WorkTrackAPI.Controllers
{
    [ApiController]
    [Route("api/test-simple")]
    public class TestSimpleController : ControllerBase
    {
        // Accessible sans authentification
        [AllowAnonymous]
        [HttpGet("public")]
        public IActionResult Public() => Ok("Accessible à tous");

        // Accessible uniquement aux Apprenants
        [Authorize(Roles = "Apprenant")]
        [HttpGet("apprenant")]
        public IActionResult Apprenant() => Ok("Bienvenue Apprenant");

        // Accessible uniquement aux Enseignants
        [Authorize(Roles = "Enseignant")]
        [HttpGet("enseignant")]
        public IActionResult Enseignant() => Ok("Bienvenue Enseignant");

        // Accessible à tout utilisateur connecté
        [Authorize]
        [HttpGet("connecte")]
        public IActionResult Connecte() => Ok("Tu es connecté !");

        // Accessible uniquement aux Responsables Pédagogiques
        [Authorize(Roles = "ResponsablePedagogique")]
        [HttpGet("pedagogie")]
        public IActionResult ResponsablePedagogique() => Ok("Bienvenue Responsable Pédagogique !");

        // Accessible uniquement aux Administrateurs pour créer une ressource
        [Authorize(Roles = "Administration")]
        [HttpPost("creer")]
        public IActionResult CreerTest([FromBody] string contenu)
        {
            return Ok($"Contenu créé : {contenu}");
        }

        // Accessible uniquement aux Administrateurs pour modifier une ressource
        [Authorize(Roles = "Administration")]
        [HttpPut("modifier/{id}")]
        public IActionResult ModifierTest(int id, [FromBody] string nouveauContenu)
        {
            return Ok($"Contenu {id} modifié : {nouveauContenu}");
        }

        // Accessible uniquement aux Administrateurs pour supprimer une ressource
        [Authorize(Roles = "Administration")]
        [HttpDelete("supprimer/{id}")]
        public IActionResult SupprimerTest(int id)
        {
            return Ok($"Contenu {id} supprimé !");
        }
    }
}
