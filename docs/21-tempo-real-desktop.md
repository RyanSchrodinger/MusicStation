# Comunicação em tempo real no Desktop

Instale `dotnet add MusicStation.Desktop package Microsoft.AspNetCore.SignalR.Client --version 10.0.11`. O Hub do patch 018 deve estar mapeado em `/hubs/comunicacao`. Não há migration.

O cliente recebe avisos sem conteúdo privado e consulta a API autenticada. Um DispatcherTimer verifica a conexão a cada cinco segundos, evita operações simultâneas e tenta reconectar. A atualização da central ocorre quando ela está aberta. O contador consulta todos os registros não lidos da conta autenticada.

No XAML de PainelAdministrativo, substitua manualmente `Não lidas nesta página:` por `Não lidas:`. Opcionalmente acrescente um TextBlock com Binding EstadoTempoReal na central.

Teste com duas contas, envio de mensagem, interrupção da API, reconexão, logout e mais de 30 notificações. A interface ainda exibe apenas a primeira página. Não há garantia de entrega de eventos durante desconexão; a consulta HTTP recupera o estado. O cliente não deve reenviar mensagens automaticamente. A conexão é encerrada ao fechar a janela e verificada no próximo ciclo após logout.
