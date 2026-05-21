using backend.Models.Requests;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace backend.Controllers
{
    /// <summary>
    /// Controller responsável pelo gerenciamento de departamentos.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DepartamentoController : ControllerBase
    {
        private readonly IDepartamentoService _service;
        public DepartamentoController(IDepartamentoService service)
        {
            _service = service;
        }

        /// <summary>
        /// Lista todos os departamentos.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var departamentos = await _service.GetAllAsync();
            return Ok(departamentos);
        }

        /// <summary>
        /// Obtém um departamento pelo ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var departamento = await _service.GetByIdAsync(id);
            if (departamento == null) return NotFound();
            return Ok(departamento);
        }

        /// <summary>
        /// Cria um novo departamento.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DepartamentoCreateRequest request)
        {
            var departamento = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = departamento.Id }, departamento);
        }

        /// <summary>
        /// Atualiza um departamento existente.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] DepartamentoUpdateRequest request)
        {
            var departamento = await _service.UpdateAsync(id, request);
            if (departamento == null) return NotFound();
            return Ok(departamento);
        }

        /// <summary>
        /// Inativa um departamento (soft delete).
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Inativar(Guid id)
        {
            var sucesso = await _service.InativarAsync(id);
            if (!sucesso) return NotFound();
            return NoContent();
        }
    }
}