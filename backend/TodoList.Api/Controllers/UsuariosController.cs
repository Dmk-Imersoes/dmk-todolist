using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoList.Api.Dtos;
using TodoList.Api.Services;

namespace TodoList.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController(ContaService contas) : ControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<UsuarioResponse>> Criar(CriarContaRequest request, CancellationToken ct)
    {
        var usuario = await contas.CriarAsync(request.Usuario, request.Senha, ct);
        return usuario is null
            ? Problem(title: "Este usuário já está em uso", statusCode: StatusCodes.Status409Conflict)
            : StatusCode(StatusCodes.Status201Created, new UsuarioResponse(usuario.Nome));
    }
}
