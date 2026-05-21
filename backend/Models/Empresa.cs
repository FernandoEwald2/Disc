using System;

namespace backend.Models
{
    using System.ComponentModel.DataAnnotations.Schema;
    public class Empresa : EntityBase
    {
        [Column("nome")]
        public string Nome { get; set; } = null!;

        [Column("cnpj")]
        public string? Cnpj { get; set; }

        public ICollection<Departamento>? Departamentos { get; set; }
    }
}