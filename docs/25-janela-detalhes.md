# Janela de detalhes de administradores

Um clique na linha abre uma Window modal com ShowDialog e Owner. A janela mostra imediatamente os dados da listagem e consulta os detalhes adicionais pela API. Erros ficam visíveis na própria janela. A edição exige justificativa e mantém os campos quando a API recusa a operação. O cadastro original não é limpo ao abrir detalhes.

O reenvio usa o endpoint administrativo do patch 028. Sucesso SMTP não garante entrega na caixa de entrada. Em caso de HTTP 503 ou 500, consulte o terminal da API e confira os User Secrets com `dotnet user-secrets list --project MusicStation.API` (não compartilhe senhas ou chaves). A causa do erro SMTP anterior ainda não foi identificada.
