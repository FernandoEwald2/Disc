using System;

namespace backend.Models.Responses
{
    public class DepartamentoResponse
    {
        public Guid Id { get; set; }
        public Guid EmpresaId { get; set; }
        public string Nome { get; set; } = null!;
        public bool Ativo { get; set; }
        public DateTime CriadoEm { get; set; }
    }
}