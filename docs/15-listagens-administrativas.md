# Listagens administrativas no Desktop

As filas de profissionais e empresas e a auditoria consultam a API autenticada, com páginas de 20 registros. A aprovação e rejeição exigem confirmação; a rejeição exige justificativa. A API continua responsável pelas permissões e regras de negócio. Não há acesso direto ao banco pelo WPF.

Teste com a API HTTPS em execução: entre como superadministrador, consulte as filas, selecione um perfil pendente, registre uma decisão e consulte a auditoria. Teste também com uma conta sem a permissão correspondente. Listas vazias são esperadas se não houver registros.

Pendências: renovação automática do token, dashboard com totais, gestão de pessoas, comunicação e controle de concorrência no servidor. A paginação permite consultar uma página vazia após uma página completa. Não há migration nova.
