using backend.Models.Requests;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace backend.Controllers
{
    /// <summary>
    /// Controller responsável pelo gerenciamento de perfis.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PerfilController : ControllerBase
    {
        private readonly IPerfilService _service;
        /// <summary>
        /// Construtor do PerfilController.
        /// </summary>
        public PerfilController(IPerfilService service)
        {
            _service = service;
        }

        /// <summary>
        /// Lista todos os perfis.
        /// </summary>
        /// <returns>Lista de perfis.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(object), 200)]
        public async Task<IActionResult> GetAll()
        {
            var perfis = await _service.GetAllAsync();
            return Ok(perfis);
        }

        /// <summary>
        /// Obtém um perfil pelo ID.
        /// </summary>
        /// <param name="id">ID do perfil.</param>
        /// <returns>Perfil encontrado ou NotFound.</returns>
        /// <response code="200">Perfil encontrado.</response>
        /// <response code="404">Perfil não encontrado.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var perfil = await _service.GetByIdAsync(id);
            if (perfil == null) return NotFound();
            return Ok(perfil);
        }

        /// <summary>
        /// Cria um novo perfil.
        /// </summary>
        /// <param name="request">Dados para criação do perfil.</param>
        /// <returns>Perfil criado ou erro de nome duplicado.</returns>
        /// <response code="201">Perfil criado com sucesso.</response>
        /// <response code="400">Nome de perfil já existe.</response>
        [HttpPost]
        [ProducesResponseType(typeof(object), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] PerfilCreateRequest request)
        {
            var perfil = await _service.CreateAsync(request);
            if (perfil == null) return BadRequest("Nome de perfil já existe.");
            return CreatedAtAction(nameof(GetById), new { id = perfil.Id }, perfil);
        }

        /// <summary>
        /// Atualiza um perfil existente.
        /// </summary>
        /// <param name="id">ID do perfil.</param>
        /// <param name="request">Dados para atualização.</param>
        /// <returns>Perfil atualizado ou erro de nome duplicado/não encontrado.</returns>
        /// <response code="200">Perfil atualizado.</response>
        /// <response code="400">Nome de perfil já existe ou perfil não encontrado.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Update(Guid id, [FromBody] PerfilUpdateRequest request)
        {
            var perfil = await _service.UpdateAsync(id, request);
            if (perfil == null) return BadRequest("Nome de perfil já existe ou perfil não encontrado.");
            return Ok(perfil);
        }

        /// <summary>
        /// Inativa um perfil (soft delete).
        /// </summary>
        /// <param name="id">ID do perfil.</param>
        /// <returns>NoContent ou NotFound.</returns>
        /// <response code="204">Perfil inativado com sucesso.</response>
        /// <response code="404">Perfil não encontrado.</response>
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