using MusicStation.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// A API centraliza o acesso ao banco de dados.
var conexao = builder.Configuration.GetConnectionString("MusicStation")
    ?? throw new InvalidOperationException("Configure a conexão MusicStation por User Secrets ou variável de ambiente.");
builder.Services.AdicionarInfraestrutura(conexao);

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
