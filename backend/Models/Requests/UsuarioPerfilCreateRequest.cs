using System;

namespace backend.Models.Requests
{
    public class UsuarioPerfilCreateRequest
    {
        public Guid UsuarioId { get; set; }
        public Guid PerfilId { get; set; }
    }
}