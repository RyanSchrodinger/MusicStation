using MusicStation.Infrastructure;
using MusicStation.API.Autenticacao;
using MusicStation.API.Seguranca;

var builder = WebApplication.CreateBuilder(args);

// A API centraliza o acesso ao banco de dados.
var conexao = builder.Configuration.GetConnectionString("MusicStation")
    ?? throw new InvalidOperationException("Configure a conexão MusicStation por User Secrets ou variável de ambiente.");
builder.Services.AdicionarInfraestrutura(conexao);
builder.Services.AdicionarAutenticacaoMusicStation(builder.Configuration);

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AdicionarSegurancaConta();
builder.Services.AddSignalR();
var app = builder.Build();

// Inicialização explícita, somente em desenvolvimento.
if (args.Contains("--inicializar-banco"))
{
    if (!app.Environment.IsDevelopment())
        throw new InvalidOperationException("Inicialização permitida apenas em desenvolvimento.");

    await using var escopo = app.Services.CreateAsyncScope();
    await InicializacaoBanco.ExecutarAsync(escopo.ServiceProvider, app.Configuration);
    return;
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<MusicStation.API.Comunicacao.ComunicacaoHub>(
    "/hubs/comunicacao",
    opcoes => opcoes.CloseOnAuthenticationExpiration = true);

app.Run();
