namespace backend.Models.Requests
{
    public class UsuarioCreateRequest
    {
        public string Nome { get; set; }
        public string Login { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
    }
}