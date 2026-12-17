using Microsoft.EntityFrameworkCore;
using TodoList.Api.Data;
using TodoList.Api.Models;

namespace TodoList.Api.Services;

/// <summary>
/// Toda operação recebe o id do usuário logado e só alcança as tarefas dele (RN01).
/// Tarefa inexistente e tarefa de outro usuário têm o mesmo resultado.
/// </summary>
public class TarefaService(TodoListContext db)
{
    public Task<List<Tarefa>> ListarAsync(long usuarioId, CancellationToken ct) =>
        db.Tarefas.AsNoTracking()
            .Where(t => t.UsuarioId == usuarioId)
            .OrderByDescending(t => t.CriadaEm).ThenByDescending(t => t.Id)
            .ToListAsync(ct);

    public async Task<Tarefa> CriarAsync(
        long usuarioId, string titulo, string? descricao, Situacao situacao, CancellationToken ct)
    {
        var tarefa = new Tarefa
        {
            UsuarioId = usuarioId,
            Titulo = titulo,
            Descricao = descricao,
            Situacao = situacao,
            CriadaEm = DateTime.UtcNow
        };
        db.Tarefas.Add(tarefa);
        await db.SaveChangesAsync(ct);
        return tarefa;
    }

    public Task<Tarefa?> EditarAsync(
        long usuarioId, long id, string titulo, string? descricao, CancellationToken ct) =>
        AlterarAsync(usuarioId, id, t => (t.Titulo, t.Descricao) = (titulo, descricao), ct);

    public Task<Tarefa?> AlterarSituacaoAsync(
        long usuarioId, long id, Situacao situacao, CancellationToken ct) =>
        AlterarAsync(usuarioId, id, t => t.Situacao = situacao, ct);

    /// <returns><c>false</c> se a tarefa não for encontrada.</returns>
    public async Task<bool> ExcluirAsync(long usuarioId, long id, CancellationToken ct) =>
        await db.Tarefas.Where(t => t.Id == id && t.UsuarioId == usuarioId).ExecuteDeleteAsync(ct) > 0;

    private async Task<Tarefa?> AlterarAsync(long usuarioId, long id, Action<Tarefa> alterar, CancellationToken ct)
    {
        var tarefa = await db.Tarefas.SingleOrDefaultAsync(t => t.Id == id && t.UsuarioId == usuarioId, ct);
        if (tarefa is null) return null;

        alterar(tarefa);
        try
        {
            await db.SaveChangesAsync(ct);
            return tarefa;
        }
        // A tarefa foi excluída entre a leitura e a gravação.
        catch (DbUpdateConcurrencyException)
        {
            return null;
        }
    }
}
