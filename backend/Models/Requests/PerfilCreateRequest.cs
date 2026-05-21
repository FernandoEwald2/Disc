namespace backend.Models.Requests
{
    public class PerfilCreateRequest
    {
        public string Nome { get; set; } = null!;
        public string? Descricao { get; set; }
    }
}