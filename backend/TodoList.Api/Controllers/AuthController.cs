using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoList.Api.Dtos;
using TodoList.Api.Services;

namespace TodoList.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(ContaService contas, TokenService tokens, IWebHostEnvironment ambiente) : ControllerBase
{
    public const string Cookie = "todolist_sessao";

    // O Safari recusa cookies Secure em http://localhost, por isso a exceção em desenvolvimento.
    private CookieOptions OpcoesDoCookie => new()
    {
        HttpOnly = true,
        Secure = !ambiente.IsDevelopment(),
        SameSite = SameSiteMode.Strict,
        Path = "/api"
    };

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var usuario = await contas.AutenticarAsync(request.Usuario, request.Senha, ct);
        if (usuario is null)
            return Problem(title: "Usuário ou senha inválidos", statusCode: StatusCodes.Status401Unauthorized);

        var opcoes = OpcoesDoCookie;
        opcoes.MaxAge = TokenService.Validade;
        Response.Cookies.Append(Cookie, tokens.Gerar(usuario.Id), opcoes);
        return NoContent();
    }

    [HttpGet("me")]
    public async Task<ActionResult<UsuarioResponse>> Me(CancellationToken ct)
    {
        var nome = await contas.ObterNomeAsync(User.ObterId(), ct);
        return nome is null ? Unauthorized() : new UsuarioResponse(nome);
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(Cookie, OpcoesDoCookie);
        return NoContent();
    }
}
