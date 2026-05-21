using System;

namespace backend.Models
{
    using System.ComponentModel.DataAnnotations.Schema;
    public class Departamento : EntityBase
    {
        [Column("empresa_id")]
        public Guid EmpresaId { get; set; }

        [Column("nome")]
        public string Nome { get; set; } = null!;

        public Empresa Empresa { get; set; } = null!;
    }
}