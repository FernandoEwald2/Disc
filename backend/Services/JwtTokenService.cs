using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Disc.Api.Entities;
using Microsoft.IdentityModel.Tokens;

namespace Disc.Api.Services;

public class JwtTokenService(IConfiguration configuration)
{
    public const string Issuer = "DiscApi";
    public const string Audience = "DiscApiUsers";
    public static readonly TimeSpan Validade = TimeSpan.FromHours(8);

    /// <summary>
    /// A chave vem da variável de ambiente JWT_SECRET (nunca versionada).
    /// </summary>
    public static SymmetricSecurityKey ObterChave(IConfiguration configuration)
    {
        var chave = Environment.GetEnvironmentVariable("JWT_SECRET") ?? configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(chave) || chave.Length < 32)
            throw new InvalidOperationException("Defina a variável de ambiente JWT_SECRET com pelo menos 32 caracteres.");
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chave));
    }

    public (string Token, DateTime ExpiraEm) Gerar(Usuario usuario, IEnumerable<string> perfis)
    {
        var expiraEm = DateTime.UtcNow.Add(Validade);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Login),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("uid", usuario.Id.ToString()),
            new("nome", usuario.Nome),
            new(SessaoValidador.Claim, usuario.VersaoSessao.ToString()),
        };
        claims.AddRange(perfis.Select(p => new Claim("role", p)));

        var token = new JwtSecurityToken(Issuer, Audience, claims, expires: expiraEm,
            signingCredentials: new SigningCredentials(ObterChave(configuration), SecurityAlgorithms.HmacSha256));
        return (new JwtSecurityTokenHandler().WriteToken(token), expiraEm);
    }
}
