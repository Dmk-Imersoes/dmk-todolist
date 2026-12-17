using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace TodoList.Tests;

public class ContaESessaoTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    private const string Senha = "senha-correta";

    private static string NovoNome() => "u" + Guid.NewGuid().ToString("N")[..12];

    private static Task<HttpResponseMessage> Criar(HttpClient cliente, string? usuario, string? senha = Senha) =>
        cliente.PostAsJsonAsync("/api/usuarios", new { usuario, senha });

    private static Task<HttpResponseMessage> Entrar(HttpClient cliente, string usuario, string senha = Senha) =>
        cliente.PostAsJsonAsync("/api/auth/login", new { usuario, senha });

    private static async Task<JsonElement> Json(HttpResponseMessage resposta) =>
        await resposta.Content.ReadFromJsonAsync<JsonElement>();

    [Fact]
    public async Task Cria_conta_entra_e_sai()
    {
        var cliente = api.CriarCliente();
        var nome = NovoNome();

        Assert.Equal(HttpStatusCode.Created, (await Criar(cliente, nome)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/auth/me")).StatusCode);

        var login = await Entrar(cliente, nome);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
        var cookie = login.Headers.GetValues("Set-Cookie").Single().ToLowerInvariant();
        Assert.Contains("httponly", cookie);
        Assert.Contains("secure", cookie);
        Assert.Contains("samesite=strict", cookie);

        var me = await cliente.GetAsync("/api/auth/me");
        Assert.Equal(nome, (await Json(me)).GetProperty("usuario").GetString());

        Assert.Equal(HttpStatusCode.NoContent, (await cliente.PostAsync("/api/auth/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task Recusa_usuario_repetido_com_diferenca_de_maiusculas()
    {
        var cliente = api.CriarCliente();
        var nome = NovoNome();
        await Criar(cliente, nome);

        var resposta = await Criar(cliente, nome.ToUpperInvariant());

        Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
        Assert.Equal("Este usuário já está em uso", (await Json(resposta)).GetProperty("title").GetString());
    }

    [Fact]
    public async Task Cadastros_simultaneos_criam_uma_so_conta()
    {
        var cliente = api.CriarCliente();
        var nome = NovoNome();

        var respostas = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => Criar(cliente, nome)));

        Assert.Single(respostas, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Equal(4, respostas.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }

    [Theory]
    [InlineData("ab", Senha, "usuario")]
    [InlineData("joão", Senha, "usuario")]
    [InlineData("com espaço", Senha, "usuario")]
    [InlineData("a234567890123456789012345678901", Senha, "usuario")]
    [InlineData("", Senha, "usuario")]
    [InlineData(null, Senha, "usuario")]
    [InlineData("valido", "1234567", "senha")]
    [InlineData("valido", "", "senha")]
    [InlineData("valido", null, "senha")]
    public async Task Recusa_cadastro_invalido_e_indica_o_campo(string? usuario, string? senha, string campo)
    {
        var resposta = await Criar(api.CriarCliente(), usuario, senha);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.True((await Json(resposta)).GetProperty("errors").TryGetProperty(campo, out _));
    }

    [Fact]
    public async Task Senha_e_gravada_somente_como_hash()
    {
        var nome = NovoNome();
        await Criar(api.CriarCliente(), nome);

        await api.NoBancoAsync(async db =>
        {
            var usuario = await db.Usuarios.SingleAsync(u => u.Nome == nome);
            Assert.DoesNotContain(Senha, usuario.SenhaHash);
            Assert.True(usuario.SenhaHash.Length > 60);
        });
    }

    [Fact]
    public async Task Usuario_inexistente_e_senha_errada_tem_a_mesma_resposta()
    {
        var cliente = api.CriarCliente();
        var nome = NovoNome();
        await Criar(cliente, nome);

        var senhaErrada = await Entrar(cliente, nome, "senha-errada");
        var inexistente = await Entrar(cliente, NovoNome());

        Assert.Equal(HttpStatusCode.Unauthorized, senhaErrada.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, inexistente.StatusCode);
        Assert.Equal("Usuário ou senha inválidos", (await Json(senhaErrada)).GetProperty("title").GetString());
        Assert.Equal("Usuário ou senha inválidos", (await Json(inexistente)).GetProperty("title").GetString());
    }

    [Theory]
    [InlineData(5, ApiFixture.ChaveJwt, HttpStatusCode.OK)]
    [InlineData(-1, ApiFixture.ChaveJwt, HttpStatusCode.Unauthorized)]
    [InlineData(5, "b3V0cmEtY2hhdmUtb3V0cmEtY2hhdmUtb3V0cmEtY2hhdmU=", HttpStatusCode.Unauthorized)]
    public async Task Aceita_somente_token_vigente_e_assinado_pela_api(
        int minutosAteExpirar, string chave, HttpStatusCode esperado)
    {
        var nome = NovoNome();
        await Criar(api.CriarCliente(), nome);
        long id = 0;
        await api.NoBancoAsync(async db => id = (await db.Usuarios.SingleAsync(u => u.Nome == nome)).Id);

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Claims = new Dictionary<string, object> { ["sub"] = id.ToString() },
            Issuer = "todolist-api",
            Audience = "todolist-web",
            IssuedAt = DateTime.UtcNow.AddHours(-1),
            NotBefore = DateTime.UtcNow.AddHours(-1),
            Expires = DateTime.UtcNow.AddMinutes(minutosAteExpirar),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Convert.FromBase64String(chave)), SecurityAlgorithms.HmacSha256)
        });
        var requisicao = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        requisicao.Headers.Add("Cookie", $"todolist_sessao={token}");

        Assert.Equal(esperado, (await api.CriarCliente().SendAsync(requisicao)).StatusCode);
    }

    [Fact]
    public async Task Situacao_no_banco_aceita_somente_a_grafia_exata()
    {
        var nome = NovoNome();
        await Criar(api.CriarCliente(), nome);

        await api.NoBancoAsync(async db =>
        {
            var id = (await db.Usuarios.SingleAsync(u => u.Nome == nome)).Id;
            await Assert.ThrowsAnyAsync<Exception>(() => db.Database.ExecuteSqlAsync(
                $"INSERT INTO tarefas (usuario_id, titulo, situacao, criada_em) VALUES ({id}, 'a', 'pendente', NOW(6))"));
            Assert.Equal(1, await db.Database.ExecuteSqlAsync(
                $"INSERT INTO tarefas (usuario_id, titulo, criada_em) VALUES ({id}, 'a', NOW(6))"));
        });
    }
}
