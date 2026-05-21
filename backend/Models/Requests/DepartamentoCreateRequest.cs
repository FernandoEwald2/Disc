using System;

namespace backend.Models.Requests
{
    public class DepartamentoCreateRequest
    {
        public Guid EmpresaId { get; set; }
        public string Nome { get; set; } = null!;
    }
}