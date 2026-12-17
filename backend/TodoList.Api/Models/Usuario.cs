namespace TodoList.Api.Models;

public class Usuario
{
    public long Id { get; set; }

    /// <summary>Nome de login, gravado na coluna <c>usuario</c>.</summary>
    public required string Nome { get; set; }

    public string SenhaHash { get; set; } = "";
}
