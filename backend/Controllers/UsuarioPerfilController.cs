using backend.Models.Requests;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace backend.Controllers
{
    /// <summary>
    /// Controller responsável pelo gerenciamento do vínculo usuário-perfil.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsuarioPerfilController : ControllerBase
    {
        private readonly IUsuarioPerfilService _service;
        /// <summary>
        /// Construtor do UsuarioPerfilController.
        /// </summary>
        public UsuarioPerfilController(IUsuarioPerfilService service)
        {
            _service = service;
        }

        /// <summary>
        /// Lista todos os vínculos usuário-perfil.
        /// </summary>
        /// <returns>Lista de vínculos.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(object), 200)]
        public async Task<IActionResult> GetAll()
        {
            var vinculos = await _service.GetAllAsync();
            return Ok(vinculos);
        }

        /// <summary>
        /// Obtém um vínculo usuário-perfil pelo ID.
        /// </summary>
        /// <param name="id">ID do vínculo.</param>
        /// <returns>Vínculo encontrado ou NotFound.</returns>
        /// <response code="200">Vínculo encontrado.</response>
        /// <response code="404">Vínculo não encontrado.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var vinculo = await _service.GetByIdAsync(id);
            if (vinculo == null) return NotFound();
            return Ok(vinculo);
        }

        /// <summary>
        /// Cria um novo vínculo usuário-perfil.
        /// </summary>
        /// <param name="request">Dados para criação do vínculo.</param>
        /// <returns>Vínculo criado ou erro de duplicidade.</returns>
        /// <response code="201">Vínculo criado com sucesso.</response>
        /// <response code="400">Vínculo já existe.</response>
        [HttpPost]
        [ProducesResponseType(typeof(object), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] UsuarioPerfilCreateRequest request)
        {
            var vinculo = await _service.CreateAsync(request);
            if (vinculo == null) return BadRequest("Vínculo já existe.");
            return CreatedAtAction(nameof(GetById), new { id = vinculo.Id }, vinculo);
        }

        /// <summary>
        /// Inativa um vínculo usuário-perfil (soft delete).
        /// </summary>
        /// <param name="id">ID do vínculo.</param>
        /// <returns>NoContent ou NotFound.</returns>
        /// <response code="204">Vínculo inativado com sucesso.</response>
        /// <response code="404">Vínculo não encontrado.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Inativar(Guid id)
        {
            var sucesso = await _service.InativarAsync(id);
            if (!sucesso) return NotFound();
            return NoContent();
        }
    }
}