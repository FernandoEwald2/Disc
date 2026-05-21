namespace backend.Models.Requests
{
    public class PerfilUpdateRequest
    {
        public string Nome { get; set; } = null!;
        public string? Descricao { get; set; }
    }
}