using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace TodoList.Api.Services;

public record JwtConfig(SymmetricSecurityKey Chave, string Emissor, string Audiencia)
{
    private const int TamanhoMinimoDaChave = 32;

    public static JwtConfig Ler(IConfiguration configuration)
    {
        var chave = new byte[256];
        if (!Convert.TryFromBase64String(configuration["Jwt:Chave"] ?? "", chave, out var tamanho)
            || tamanho < TamanhoMinimoDaChave)
        {
            throw new InvalidOperationException(
                "Defina a variável Jwt__Chave com pelo menos 32 bytes em Base64. Gere uma com: openssl rand -base64 32");
        }

        return new JwtConfig(
            new SymmetricSecurityKey(chave[..tamanho]),
            configuration["Jwt:Emissor"] ?? throw new InvalidOperationException("Defina Jwt:Emissor."),
            configuration["Jwt:Audiencia"] ?? throw new InvalidOperationException("Defina Jwt:Audiencia."));
    }
}

public class TokenService(JwtConfig config)
{
    public static readonly TimeSpan Validade = TimeSpan.FromHours(8);

    public string Gerar(long usuarioId)
    {
        var agora = DateTime.UtcNow;
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([new Claim(JwtRegisteredClaimNames.Sub, usuarioId.ToString())]),
            Issuer = config.Emissor,
            Audience = config.Audiencia,
            IssuedAt = agora,
            NotBefore = agora,
            Expires = agora + Validade,
            SigningCredentials = new SigningCredentials(config.Chave, SecurityAlgorithms.HmacSha256)
        });
    }
}
