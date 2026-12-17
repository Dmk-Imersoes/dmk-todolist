using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TodoList.Api.Controllers;
using TodoList.Api.Data;
using TodoList.Api.Models;
using TodoList.Api.Services;

var builder = WebApplication.CreateBuilder(args);

var conexao = builder.Configuration.GetConnectionString("TodoList")
    ?? throw new InvalidOperationException("Defina a variável ConnectionStrings__TodoList.");
var jwt = JwtConfig.Ler(builder.Configuration);

builder.Services.AddDbContext<TodoListContext>(o => o.UseMySQL(conexao));
builder.Services.AddSingleton(jwt);
builder.Services.AddSingleton<TokenService>();
builder.Services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddScoped<ContaService>();
builder.Services.AddScoped<TarefaService>();

builder.Services.AddProblemDetails();
builder.Services.AddControllers(o =>
    // Erros de validação usam os nomes do JSON ("usuario"), e não os das propriedades ("Usuario").
    o.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider()))
    // Situações trafegam como no banco: PENDENTE, EM_ANDAMENTO e CONCLUIDA.
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper, allowIntegerValues: false)));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MapInboundClaims = false;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = jwt.Emissor,
        ValidAudience = jwt.Audiencia,
        IssuerSigningKey = jwt.Chave,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        ClockSkew = TimeSpan.Zero
    };
    o.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            context.Token = context.Request.Cookies[AuthController.Cookie];
            return Task.CompletedTask;
        }
    };
});

// Toda rota exige login, exceto as marcadas com [AllowAnonymous] (RN02).
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser().Build());

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
