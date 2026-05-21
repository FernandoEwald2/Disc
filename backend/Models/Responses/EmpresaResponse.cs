using System;

namespace backend.Models.Responses
{
    public class EmpresaResponse
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = null!;
        public string? Cnpj { get; set; }
        public bool Ativo { get; set; }
        public DateTime CriadoEm { get; set; }
    }
}