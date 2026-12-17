using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace TodoList.Tests;

public class TarefasTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    private async Task<HttpClient> ClienteLogado()
    {
        var cliente = api.CriarCliente();
        var conta = new { usuario = "u" + Guid.NewGuid().ToString("N")[..12], senha = "senha-correta" };
        (await cliente.PostAsJsonAsync("/api/usuarios", conta)).EnsureSuccessStatusCode();
        (await cliente.PostAsJsonAsync("/api/auth/login", conta)).EnsureSuccessStatusCode();
        return cliente;
    }

    private static async Task<JsonElement> Json(HttpResponseMessage resposta) =>
        await resposta.Content.ReadFromJsonAsync<JsonElement>();

    private static async Task<JsonElement> Criar(HttpClient cliente, object tarefa)
    {
        var resposta = await cliente.PostAsJsonAsync("/api/tarefas", tarefa);
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        return await Json(resposta);
    }

    private static async Task<JsonElement[]> Listar(HttpClient cliente) =>
        (await cliente.GetFromJsonAsync<JsonElement[]>("/api/tarefas"))!;

    private static string? Texto(JsonElement tarefa, string campo) => tarefa.GetProperty(campo).GetString();

    [Fact]
    public async Task Cria_so_com_titulo_como_pendente()
    {
        var cliente = await ClienteLogado();

        await Criar(cliente, new { titulo = "  Comprar café  ", descricao = "   " });

        var tarefa = Assert.Single(await Listar(cliente));
        Assert.Equal("Comprar café", Texto(tarefa, "titulo"));
        Assert.Null(Texto(tarefa, "descricao"));
        Assert.Equal("PENDENTE", Texto(tarefa, "situacao"));
        Assert.EndsWith("Z", Texto(tarefa, "criadaEm"));
        Assert.InRange(tarefa.GetProperty("criadaEm").GetDateTime(),
            DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(1));
    }

    [Fact]
    public async Task Lista_das_mais_recentes_para_as_mais_antigas()
    {
        var cliente = await ClienteLogado();
        Assert.Empty(await Listar(cliente));

        foreach (var titulo in new[] { "A", "B", "C" })
            await Criar(cliente, new { titulo, situacao = "EM_ANDAMENTO" });

        Assert.Equal(["C", "B", "A"], (await Listar(cliente)).Select(t => Texto(t, "titulo")));
    }

    [Fact]
    public async Task Altera_situacao_em_qualquer_sentido()
    {
        var cliente = await ClienteLogado();
        var id = (await Criar(cliente, new { titulo = "A" })).GetProperty("id");

        // Inclui repetir o valor atual, que não altera nenhuma linha.
        foreach (var situacao in new[] { "CONCLUIDA", "CONCLUIDA", "PENDENTE", "EM_ANDAMENTO" })
        {
            var resposta = await cliente.PatchAsJsonAsync($"/api/tarefas/{id}/situacao", new { situacao });
            Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
            Assert.Equal(situacao, Texto(Assert.Single(await Listar(cliente)), "situacao"));
        }
    }

    [Fact]
    public async Task Edita_sem_mudar_situacao_nem_data()
    {
        var cliente = await ClienteLogado();
        await Criar(cliente, new { titulo = "A", descricao = "antes", situacao = "CONCLUIDA" });
        var antes = Assert.Single(await Listar(cliente));

        var resposta = await cliente.PutAsJsonAsync($"/api/tarefas/{antes.GetProperty("id")}",
            new { titulo = "B", descricao = "", situacao = "PENDENTE" });

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var depois = Assert.Single(await Listar(cliente));
        Assert.Equal("B", Texto(depois, "titulo"));
        Assert.Null(Texto(depois, "descricao"));
        Assert.Equal("CONCLUIDA", Texto(depois, "situacao"));
        Assert.Equal(Texto(antes, "criadaEm"), Texto(depois, "criadaEm"));
    }

    [Fact]
    public async Task Exclui_uma_unica_vez()
    {
        var cliente = await ClienteLogado();
        var id = (await Criar(cliente, new { titulo = "A" })).GetProperty("id");
        await Criar(cliente, new { titulo = "B" });

        Assert.Equal(HttpStatusCode.NoContent, (await cliente.DeleteAsync($"/api/tarefas/{id}")).StatusCode);
        Assert.Equal("B", Texto(Assert.Single(await Listar(cliente)), "titulo"));
        Assert.Equal(HttpStatusCode.NotFound, (await cliente.DeleteAsync($"/api/tarefas/{id}")).StatusCode);
    }

    [Fact]
    public async Task Tarefa_de_outro_usuario_nao_e_vista_nem_alterada()
    {
        var maria = await ClienteLogado();
        var joao = await ClienteLogado();
        var rota = $"/api/tarefas/{(await Criar(maria, new { titulo = "Da Maria" })).GetProperty("id")}";

        Assert.Empty(await Listar(joao));
        HttpResponseMessage[] tentativas =
        [
            await joao.PutAsJsonAsync(rota, new { titulo = "Do João" }),
            await joao.PatchAsJsonAsync($"{rota}/situacao", new { situacao = "CONCLUIDA" }),
            await joao.DeleteAsync(rota)
        ];

        foreach (var tentativa in tentativas)
        {
            Assert.Equal(HttpStatusCode.NotFound, tentativa.StatusCode);
            Assert.Equal("Tarefa não encontrada", Texto(await Json(tentativa), "title"));
        }
        var tarefa = Assert.Single(await Listar(maria));
        Assert.Equal("Da Maria", Texto(tarefa, "titulo"));
        Assert.Equal("PENDENTE", Texto(tarefa, "situacao"));
    }

    public static TheoryData<string?, string?, string> DadosInvalidos => new()
    {
        { "", null, "titulo" },
        { "   ", null, "titulo" },
        { null, null, "titulo" },
        { new string('a', 101), null, "titulo" },
        { "A", new string('a', 1001), "descricao" }
    };

    [Theory]
    [MemberData(nameof(DadosInvalidos))]
    public async Task Recusa_dados_invalidos_ao_criar_e_ao_editar(string? titulo, string? descricao, string campo)
    {
        var cliente = await ClienteLogado();
        var id = (await Criar(cliente, new { titulo = "Original" })).GetProperty("id");

        HttpResponseMessage[] respostas =
        [
            await cliente.PostAsJsonAsync("/api/tarefas", new { titulo, descricao }),
            await cliente.PutAsJsonAsync($"/api/tarefas/{id}", new { titulo, descricao })
        ];

        foreach (var resposta in respostas)
        {
            Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
            Assert.True((await Json(resposta)).GetProperty("errors").TryGetProperty(campo, out _));
        }
        Assert.Equal("Original", Texto(Assert.Single(await Listar(cliente)), "titulo"));
    }

    [Fact]
    public async Task Aceita_os_limites_de_tamanho()
    {
        var cliente = await ClienteLogado();

        await Criar(cliente, new { titulo = new string('ã', 100) + "  ", descricao = new string('ç', 1000) });

        Assert.Equal(1000, Texto(Assert.Single(await Listar(cliente)), "descricao")!.Length);
    }

    [Theory]
    [InlineData("""{"situacao":"CANCELADA"}""")]
    [InlineData("""{"situacao":2}""")]
    [InlineData("{}")]
    public async Task Recusa_situacao_invalida(string corpo)
    {
        var cliente = await ClienteLogado();
        var id = (await Criar(cliente, new { titulo = "A" })).GetProperty("id");

        var resposta = await cliente.PatchAsync($"/api/tarefas/{id}/situacao",
            new StringContent(corpo, null, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Theory]
    [InlineData("GET", "/api/tarefas")]
    [InlineData("POST", "/api/tarefas")]
    [InlineData("PUT", "/api/tarefas/1")]
    [InlineData("PATCH", "/api/tarefas/1/situacao")]
    [InlineData("DELETE", "/api/tarefas/1")]
    public async Task Exige_login(string metodo, string rota)
    {
        var resposta = await api.CriarCliente().SendAsync(new HttpRequestMessage(new HttpMethod(metodo), rota));

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }
}
