# Operações administrativas

O painel consulta indicadores reais de contas e lista usuários com pesquisa e paginação. Ambos os endpoints exigem a política usuarios.gerenciar. Não são expostos hashes ou tokens. A renovação de sessão ocorre antes das consultas e decisões, quando o token está próximo do vencimento. Os tokens permanecem em memória.

A alteração de status de usuários, comunicação em tempo real, notificações e animações continuam pendentes. O módulo de comunicação apresenta explicitamente esse estado. Não há migração neste pacote.
