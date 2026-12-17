using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.MySql;
using TodoList.Api.Data;

namespace TodoList.Tests;

/// <summary>Sobe a API e um MySQL real em contêiner, com a estrutura criada pelas migrations.</summary>
public class ApiFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string ChaveJwt = "dGVzdGUtdGVzdGUtdGVzdGUtdGVzdGUtdGVzdGUtdGVzdGU=";

    // Outra collation padrão no servidor prova que as migrations não dependem dela.
    private readonly MySqlContainer _mysql = new MySqlBuilder("mysql:8.4")
        .WithCommand("--collation-server=utf8mb4_bin")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Production");
        builder.UseSetting("ConnectionStrings:TodoList", _mysql.GetConnectionString());
        builder.UseSetting("Jwt:Chave", ChaveJwt);
    }

    /// <summary>Cliente com cookies próprios, como um navegador separado.</summary>
    public HttpClient CriarCliente() =>
        CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

    public async Task NoBancoAsync(Func<TodoListContext, Task> acao)
    {
        using var escopo = Services.CreateScope();
        await acao(escopo.ServiceProvider.GetRequiredService<TodoListContext>());
    }

    public async Task InitializeAsync()
    {
        await _mysql.StartAsync();
        await NoBancoAsync(db => db.Database.MigrateAsync());
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _mysql.DisposeAsync();
    }
}
