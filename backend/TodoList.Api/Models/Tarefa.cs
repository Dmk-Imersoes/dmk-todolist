namespace TodoList.Api.Models;

public class Tarefa
{
    public long Id { get; set; }
    public long UsuarioId { get; set; }
    public required string Titulo { get; set; }
    public string? Descricao { get; set; }
    public Situacao Situacao { get; set; }
    public DateTime CriadaEm { get; set; }
}

public enum Situacao
{
    Pendente,
    EmAndamento,
    Concluida
}
