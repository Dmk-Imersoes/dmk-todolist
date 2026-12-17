using Microsoft.AspNetCore.Mvc;
using TodoList.Api.Dtos;
using TodoList.Api.Models;
using TodoList.Api.Services;

namespace TodoList.Api.Controllers;

[ApiController]
[Route("api/tarefas")]
public class TarefasController(TarefaService tarefas) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<TarefaResponse>> Listar(CancellationToken ct) =>
        (await tarefas.ListarAsync(User.ObterId(), ct)).Select(TarefaResponse.De);

    [HttpPost]
    public async Task<ActionResult<TarefaResponse>> Criar(CriarTarefaRequest request, CancellationToken ct)
    {
        var tarefa = await tarefas.CriarAsync(
            User.ObterId(), request.Titulo, request.Descricao, request.Situacao, ct);
        return StatusCode(StatusCodes.Status201Created, TarefaResponse.De(tarefa));
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<TarefaResponse>> Editar(long id, EditarTarefaRequest request, CancellationToken ct) =>
        Responder(await tarefas.EditarAsync(User.ObterId(), id, request.Titulo, request.Descricao, ct));

    [HttpPatch("{id:long}/situacao")]
    public async Task<ActionResult<TarefaResponse>> AlterarSituacao(
        long id, AlterarSituacaoRequest request, CancellationToken ct) =>
        Responder(await tarefas.AlterarSituacaoAsync(User.ObterId(), id, request.Situacao!.Value, ct));

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Excluir(long id, CancellationToken ct) =>
        await tarefas.ExcluirAsync(User.ObterId(), id, ct) ? NoContent() : NaoEncontrada();

    private ActionResult<TarefaResponse> Responder(Tarefa? tarefa) =>
        tarefa is null ? NaoEncontrada() : TarefaResponse.De(tarefa);

    private ObjectResult NaoEncontrada() =>
        Problem(title: "Tarefa não encontrada", statusCode: StatusCodes.Status404NotFound);
}
