# Controle administrativo de contas

PUT /api/administracao/pessoas/{id}/status recebe ativo (booleano) e justificativa (texto obrigatório, até 1000 caracteres). Exige a política usuarios.gerenciar. Bloqueia alterações na própria conta e em contas com cargos. Atualiza o selo de segurança para invalidar sessões anteriores e registra a ação na auditoria na mesma gravação. Não exclui dados.

Testar com uma conta comum: desativar, verificar rejeição de autenticação e de tokens anteriores, reativar e autenticar novamente. Testar também acesso sem permissão, conta administrativa e justificativa vazia. Não exige migration. A interface de alteração de status e comunicação em tempo real permanecem pendentes.
