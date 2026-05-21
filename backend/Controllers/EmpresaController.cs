using backend.Models.Requests;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace backend.Controllers
{
    /// <summary>
    /// Controller responsável pelo gerenciamento de empresas.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmpresaController : ControllerBase
    {
        private readonly IEmpresaService _service;
        public EmpresaController(IEmpresaService service)
        {
            _service = service;
        }

        /// <summary>
        /// Lista todas as empresas.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var empresas = await _service.GetAllAsync();
            return Ok(empresas);
        }

        /// <summary>
        /// Obtém uma empresa pelo ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var empresa = await _service.GetByIdAsync(id);
            if (empresa == null) return NotFound();
            return Ok(empresa);
        }

        /// <summary>
        /// Cria uma nova empresa.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmpresaCreateRequest request)
        {
            var empresa = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = empresa.Id }, empresa);
        }

        /// <summary>
        /// Atualiza uma empresa existente.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] EmpresaUpdateRequest request)
        {
            var empresa = await _service.UpdateAsync(id, request);
            if (empresa == null) return NotFound();
            return Ok(empresa);
        }

        /// <summary>
        /// Inativa uma empresa (soft delete).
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