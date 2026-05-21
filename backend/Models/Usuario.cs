using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
    [Table("usuario")]
    public class Usuario : EntityBase
    {

        [Column("nome")]
        [Required]
        public string Nome { get; set; }

        [Column("login")]
        [Required]
        public string Login { get; set; }

        [Column("email")]
        [Required]
        public string Email { get; set; }

        [Column("senha_hash")]
        [Required]
        public byte[] SenhaHash { get; set; }

        [Column("senha_salt")]
        [Required]
        public byte[] SenhaSalt { get; set; }
    }
}
