using Microsoft.AspNetCore.Authorization;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace backend.Controllers
{

    /// <summary>
    /// Controller responsável pela autenticação e geração de token JWT.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly Services.IUsuarioService _usuarioService;
        private readonly Repositories.IUsuarioRepository _usuarioRepository;
        private readonly Utils.IPasswordVerifier _passwordVerifier;

        /// <summary>
        /// Construtor do AuthController.
        /// </summary>
        public AuthController(IConfiguration configuration, Services.IUsuarioService usuarioService, Repositories.IUsuarioRepository usuarioRepository, Utils.IPasswordVerifier passwordVerifier)
        {
            _usuarioService = usuarioService;
            _usuarioRepository = usuarioRepository;
            _passwordVerifier = passwordVerifier;
        }

        /// <summary>
        /// Realiza login e retorna um token JWT válido para autenticação.
        /// </summary>
        /// <param name="request">Dados de login (usuário e senha em MD5 hexadecimal).</param>
        /// <returns>Token JWT em caso de sucesso, ou Unauthorized em caso de falha.</returns>
        /// <response code="200">Login realizado com sucesso. Retorna o token JWT.</response>
        /// <response code="401">Usuário ou senha inválidos.</response>
        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var usuario = (await _usuarioRepository.GetAllAsync()).FirstOrDefault(u => u.Login == request.Username);
            if (usuario == null)
                return Unauthorized();

            if (!_passwordVerifier.VerifyPassword(request.Password, usuario.SenhaHash, usuario.SenhaSalt))
                return Unauthorized();

            var token = GenerateJwtToken(usuario.Login);
            return Ok(new { token });
        }

        private string GenerateJwtToken(string login)
        {
            var jwtKey = Environment.GetEnvironmentVariable("JWT_SECRET");
            if (string.IsNullOrEmpty(jwtKey))
                throw new Exception("JWT_SECRET não definida. Defina a variável de ambiente JWT_SECRET com a chave secreta do JWT.");
            const string jwtIssuer = "DiscApi";
            const string jwtAudience = "DiscApiUsers";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, login),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(24),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

}
