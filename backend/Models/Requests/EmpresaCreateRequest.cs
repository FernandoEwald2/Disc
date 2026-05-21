namespace backend.Models.Requests
{
    public class EmpresaCreateRequest
    {
        public string Nome { get; set; } = null!;
        public string? Cnpj { get; set; }
    }
}