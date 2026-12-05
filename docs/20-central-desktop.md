# Central de comunicação no Desktop

A central utiliza os endpoints autenticados do patch 018. Permite pesquisar contas (com a permissão de gestão de pessoas), iniciar conversas, abrir mensagens recentes, enviar texto e consultar e marcar notificações como lidas. A API continua responsável pela autorização de cada operação. A atualização é manual; a conexão SignalR do cliente ainda não foi implementada. O contador representa somente as notificações da primeira página. Conversas sem contato pesquisado exibem o identificador do participante. Não há nova migration ou pacote NuGet.

## Teste manual

Execute a API e o Desktop. Entre com duas contas administrativas ativas e confirmadas, pesquise o destinatário, inicie uma conversa e envie uma mensagem. Na outra conta, atualize a central, abra a conversa e marque a notificação como lida. Teste também uma conta sem permissão de pesquisa e a expiração da sessão. Ao sair, os dados locais da central são limpos. Não reenvie automaticamente uma mensagem cujo resultado seja desconhecido.
