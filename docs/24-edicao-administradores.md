# Consulta e edição de administradores

Selecione uma conta e clique em Ver detalhes (ou dê dois cliques). Edite os campos, informe a justificativa e confirme. O cadastro anterior permanece preenchido ao alternar entre painéis.

A API exige a política GerenciarAdministradores, protege todos os superadministradores e impede autoedição. Alterar e-mail exige nova confirmação. Alterações invalidam o selo de segurança e registram auditoria na mesma transação. Não há migration.

Teste com uma conta de Suporte: editar nome, cargo e status, conferir auditoria, tentar acessar com a sessão anterior e testar a proteção do superadministrador. Permissões individuais, recuperação de senha e histórico por conta ficam pendentes.
