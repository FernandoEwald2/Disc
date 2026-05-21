using System;

namespace backend.Models.Responses
{
    public class UsuarioPerfilResponse
    {
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public Guid PerfilId { get; set; }
        public DateTime CriadoEm { get; set; }
    }
}