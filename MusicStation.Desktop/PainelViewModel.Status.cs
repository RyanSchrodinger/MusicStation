using System;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MusicStation.Desktop;

public sealed partial class PainelViewModel
{
    public ICommand AlterarStatus { get; }
    public bool PodeAlterarStatus => ExibirPessoas && Disponivel && !Ocupado && Selecionado?.Ativo is not null;
    public string AcaoStatus => Selecionado?.Ativo switch { true => "Desativar conta", false => "Ativar conta", _ => "Selecione uma conta" };

    private async Task AlterarStatusAsync()
    {
        if (!PodeAlterarStatus || Selecionado is not { Ativo: bool ativo } item) return;
        var motivo = Justificativa.Trim();
        if (motivo.Length is 0 or > 1000) { EstadoLista = "Informe uma justificativa de até 1000 caracteres."; Atualizar(); return; }
        if (MessageBox.Show($"{AcaoStatus}: {item.Titulo}?", "Controle de acesso", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        Ocupado = true; Atualizar();
        bool sucesso = false;
        try
        {
            await RenovarSeNecessarioAsync();
            using var resposta = await api.PutAsJsonAsync($"api/administracao/pessoas/{item.Id}/status", new { Ativo = !ativo, Justificativa = motivo });
            sucesso = resposta.IsSuccessStatusCode;
            EstadoLista = sucesso ? "Status atualizado." : Erro(resposta);
        }
        catch (Exception) { EstadoLista = "Resultado não confirmado. Atualize a lista antes de tentar novamente."; }
        finally { Ocupado = false; Atualizar(); }
        if (sucesso) { await CarregarAsync(); EstadoLista = "Status atualizado. " + EstadoLista; Atualizar(); }
    }
}
