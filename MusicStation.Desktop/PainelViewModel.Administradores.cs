using System;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
namespace MusicStation.Desktop;
public sealed partial class PainelViewModel
{
    public bool ExibirAdministradores => Pagina == "Administradores" && PodeGerenciarAdministradores;
    public bool PodeGerenciarAdministradores => sessao?.Conta.Cargos.Contains("SuperAdministrador") == true;
    public async Task<AdministradorDto[]> ListarAdministradoresAsync(int pagina)
    {
        await RenovarSeNecessarioAsync();
        return await api.GetFromJsonAsync<AdministradorDto[]>($"api/administracao/administradores?pagina={pagina}") ?? [];
    }
    public async Task CriarAdministradorAsync(string nome, string nomeUsuario, string email, string senha, string cargo)
    {
        await RenovarSeNecessarioAsync();
        using var resposta = await api.PostAsJsonAsync("api/administracao/administradores", new { nome, nomeUsuario, email, senha, cargo });
        resposta.EnsureSuccessStatusCode();
    }
    public sealed record AdministradorDto(Guid Id, string NomeCompleto, string UserName, string Email, bool Ativo, bool EmailConfirmed, string Cargo);
}
