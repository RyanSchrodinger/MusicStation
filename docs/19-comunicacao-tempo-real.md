# Comunicação e notificações

No Program.cs, antes de builder.Build(), adicionar `builder.Services.AddSignalR();`.
Antes de app.Run(), adicionar `app.MapHub<MusicStation.API.Comunicacao.ComunicacaoHub>("/hubs/comunicacao", opcoes => opcoes.CloseOnAuthenticationExpiration = true);`.

O hub aceita conexões autenticadas. O cliente .NET deve fornecer o JWT pelo AccessTokenProvider. Clientes de navegador que usam WebSocket exigirão configuração específica de leitura do token na query string, restrita à rota do hub, em etapa futura. Não registrar tokens em logs.

A API persiste mensagens e notificações antes de emitir ComunicacaoAtualizada. O evento não contém conteúdo privado. O cliente deve consultar novamente os endpoints autenticados. A revogação de sessão não encerra imediatamente uma conexão já estabelecida; por isso o hub não oferece métodos de envio nem distribui conteúdo privado.

Endpoints em /api/comunicacao: GET conversas, POST conversas/{destinatario}, GET e POST conversas/{id}/mensagens (POST recebe conteudo), GET notificacoes, POST notificacoes/{id}/ler. Listagens paginadas. Somente participantes acessam mensagens e somente o destinatário acessa notificações. Conversas entre contas ativas e confirmadas são permitidas; regras de bloqueio, moderação e limites de envio serão acrescentadas antes da publicação.

Não há migration nova: depende da migration AdicionarComunicacaoInteracao. A interface WPF e a reconexão automática ainda não estão incluídas. Testar com duas contas e verificar que uma terceira não consegue consultar a conversa.
