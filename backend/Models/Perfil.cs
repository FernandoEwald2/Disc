using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    using System.ComponentModel.DataAnnotations.Schema;
    public class Perfil : EntityBase
    {
        [Required]
        [Column("nome")]
        public string Nome { get; set; } = null!;

        [Column("descricao")]
        public string? Descricao { get; set; }
    }
}