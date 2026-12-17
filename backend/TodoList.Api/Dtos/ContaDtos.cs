using System.ComponentModel.DataAnnotations;

namespace TodoList.Api.Dtos;

public class CriarContaRequest
{
    [Required(ErrorMessage = "Informe o usuário")]
    [RegularExpression("[A-Za-z0-9._-]{3,30}",
        ErrorMessage = "Use de 3 a 30 caracteres: letras sem acento, números, ponto, hífen ou sublinhado")]
    public string Usuario { get; init; } = "";

    [Required(AllowEmptyStrings = true, ErrorMessage = "Informe a senha")]
    [StringLength(64, MinimumLength = 8, ErrorMessage = "Use de 8 a 64 caracteres")]
    public string Senha { get; init; } = "";
}

public class LoginRequest
{
    [Required(ErrorMessage = "Informe o usuário")]
    public string Usuario { get; init; } = "";

    [Required(AllowEmptyStrings = true, ErrorMessage = "Informe a senha")]
    [MinLength(1, ErrorMessage = "Informe a senha")]
    public string Senha { get; init; } = "";
}

public record UsuarioResponse(string Usuario);
