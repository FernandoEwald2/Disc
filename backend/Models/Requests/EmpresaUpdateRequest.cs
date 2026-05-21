namespace backend.Models.Requests
{
    public class EmpresaUpdateRequest
    {
        public string Nome { get; set; } = null!;
        public string? Cnpj { get; set; }
    }
}