using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using TodoList.Api.Data;
using TodoList.Api.Models;

namespace TodoList.Api.Services;

public class ContaService(TodoListContext db, IPasswordHasher<Usuario> hasher)
{
    private static readonly Usuario UsuarioFicticio = new() { Nome = "" };
    private static string? _hashFicticio;

    /// <returns>A conta criada, ou <c>null</c> se o nome já estiver em uso.</returns>
    public async Task<Usuario?> CriarAsync(string nome, string senha, CancellationToken ct)
    {
        var usuario = new Usuario { Nome = nome };
        usuario.SenhaHash = hasher.HashPassword(usuario, senha);
        db.Usuarios.Add(usuario);

        try
        {
            await db.SaveChangesAsync(ct);
            return usuario;
        }
        // O índice único decide, e não uma consulta prévia, para cobrir cadastros simultâneos.
        catch (DbUpdateException e) when (e.InnerException is MySqlException { Number: (int)MySqlErrorCode.DuplicateKeyEntry })
        {
            return null;
        }
    }

    /// <returns>O usuário, ou <c>null</c> se o nome ou a senha estiverem incorretos.</returns>
    public async Task<Usuario?> AutenticarAsync(string nome, string senha, CancellationToken ct)
    {
        var usuario = await db.Usuarios.AsNoTracking().SingleOrDefaultAsync(u => u.Nome == nome, ct);

        // Sem usuário, confere um hash fictício: o tempo de resposta não revela se o nome existe (RN04).
        var hash = usuario?.SenhaHash
            ?? (_hashFicticio ??= hasher.HashPassword(UsuarioFicticio, Guid.NewGuid().ToString()));
        var resultado = hasher.VerifyHashedPassword(usuario ?? UsuarioFicticio, hash, senha);

        return resultado == PasswordVerificationResult.Failed ? null : usuario;
    }

    public Task<string?> ObterNomeAsync(long id, CancellationToken ct) =>
        db.Usuarios.Where(u => u.Id == id).Select(u => (string?)u.Nome).SingleOrDefaultAsync(ct);
}
