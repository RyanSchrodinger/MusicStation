using System;
using System.Threading.Tasks;
using System.Windows.Threading;
using Microsoft.AspNetCore.SignalR.Client;

namespace MusicStation.Desktop;

public sealed partial class PainelViewModel
{
    private readonly DispatcherTimer relogioTempoReal = new() { Interval = TimeSpan.FromSeconds(5) };
    private HubConnection? conexaoTempoReal;
    private Guid? usuarioTempoReal;
    private bool sincronizandoTempoReal;
    private bool encerrandoTempoReal;
    private bool atualizacaoPendente = true;
    public string EstadoTempoReal => conexaoTempoReal?.State == HubConnectionState.Connected ? "Conectado" : "Reconectando / atualização periódica";

    public void IniciarTempoReal()
    {
        relogioTempoReal.Tick -= TickTempoReal;
        relogioTempoReal.Tick += TickTempoReal;
        relogioTempoReal.Start();
    }

    private async void TickTempoReal(object? sender, EventArgs e)
    {
        if (encerrandoTempoReal || sincronizandoTempoReal || Ocupado || !Disponivel) return;
        sincronizandoTempoReal = true;
        try
        {
            if (sessao is null || usuarioTempoReal != sessao.Conta.Id)
            {
                if (conexaoTempoReal is not null) await conexaoTempoReal.DisposeAsync();
                conexaoTempoReal = null; usuarioTempoReal = sessao?.Conta.Id;
                atualizacaoPendente = true;
            }
            if (sessao is null) return;
            if (conexaoTempoReal is null)
            {
                var dispatcher = relogioTempoReal.Dispatcher;
                conexaoTempoReal = new HubConnectionBuilder()
                    .WithUrl(new Uri(api.BaseAddress!, "hubs/comunicacao"), opcoes =>
                    {
                        opcoes.AccessTokenProvider = () => Task.FromResult<string?>(sessao?.AccessToken);
                    }).WithAutomaticReconnect().Build();
                conexaoTempoReal.On("ComunicacaoAtualizada", async () => { await dispatcher.InvokeAsync(() => { atualizacaoPendente = true; }); });
            }
            if (conexaoTempoReal.State == HubConnectionState.Disconnected)
            {
                // Renovação usa a mesma exclusão de operações da interface.
                Ocupado = true; Atualizar();
                try { await RenovarSeNecessarioAsync(); await conexaoTempoReal.StartAsync(); }
                finally { Ocupado = false; Atualizar(); }
                atualizacaoPendente = true;
            }
            if (ExibirComunicacao && (atualizacaoPendente || conexaoTempoReal.State != HubConnectionState.Connected))
            {
                atualizacaoPendente = false;
                await OperacaoChat(ConsultarChat);
            }
        }
        catch (Exception) { atualizacaoPendente = true; }
        finally { sincronizandoTempoReal = false; Atualizar(); }
    }

    public async Task EncerrarTempoRealAsync()
    {
        encerrandoTempoReal = true;
        relogioTempoReal.Stop();
        while (sincronizandoTempoReal) await Task.Delay(50);
        if (conexaoTempoReal is not null) await conexaoTempoReal.DisposeAsync();
    }
}
