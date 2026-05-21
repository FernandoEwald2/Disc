using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
    public class UsuarioPerfil
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Required]
        [Column("usuario_id")]
        public Guid UsuarioId { get; set; }

        [Required]
        [Column("perfil_id")]
        public Guid PerfilId { get; set; }

        [Column("criado_em")]
        public DateTime CriadoEm { get; set; }

        // Navegação (opcional)
        public Usuario? Usuario { get; set; }
        public Perfil? Perfil { get; set; }
    }
}