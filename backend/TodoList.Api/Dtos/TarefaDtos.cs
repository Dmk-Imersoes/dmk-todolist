using System.ComponentModel.DataAnnotations;
using TodoList.Api.Models;

namespace TodoList.Api.Dtos;

public class EditarTarefaRequest
{
    private readonly string _titulo = "";
    private readonly string? _descricao;

    // Os espaços das pontas saem antes da validação e não contam para o limite.
    [Required(ErrorMessage = "Informe o título")]
    [StringLength(100, ErrorMessage = "Use até 100 caracteres")]
    public string Titulo { get => _titulo; init => _titulo = value?.Trim() ?? ""; }

    [StringLength(1000, ErrorMessage = "Use até 1000 caracteres")]
    public string? Descricao
    {
        get => _descricao;
        init => _descricao = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}

public class CriarTarefaRequest : EditarTarefaRequest
{
    public Situacao Situacao { get; init; } = Situacao.Pendente;
}

public class AlterarSituacaoRequest
{
    [Required(ErrorMessage = "Informe a situação")]
    public Situacao? Situacao { get; init; }
}

public record TarefaResponse(long Id, string Titulo, string? Descricao, Situacao Situacao, DateTime CriadaEm)
{
    public static TarefaResponse De(Tarefa t) => new(t.Id, t.Titulo, t.Descricao, t.Situacao, t.CriadaEm);
}
