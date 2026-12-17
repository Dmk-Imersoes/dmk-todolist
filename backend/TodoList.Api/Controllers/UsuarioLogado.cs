using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace TodoList.Api.Controllers;

public static class UsuarioLogado
{
    /// <summary>Id do usuário, sempre lido do token e nunca da requisição.</summary>
    public static long ObterId(this ClaimsPrincipal usuario) =>
        long.Parse(usuario.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);
}
