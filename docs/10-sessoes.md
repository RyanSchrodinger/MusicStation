# Sessões e renovação de tokens

O login cria uma sessão com prazo absoluto de sete dias. O JWT dura 15 minutos e contém o identificador da sessão. O banco armazena SHA-256 de um token aleatório de 256 bits, nunca o token original.

POST /api/autenticacao/renovar: corpo { "refreshToken": "..." }. Retorna novos tokens. Substitua o refresh anterior; ele não pode ser usado novamente. Uma atualização condicional impede duas renovações concorrentes. Não há detecção de reutilização com revogação de toda a sessão nesta etapa.

POST /api/autenticacao/sair: envie Authorization: Bearer com JWT válido. Retorna 204 e revoga a sessão. JWTs anteriores dessa sessão também deixam de funcionar. Se o JWT expirou, renove antes de sair.

Tokens anteriores ao patch não possuem sid e serão rejeitados. Faça login novamente. Use HTTPS; não registre tokens em logs. A persistência segura no cliente, limitação de requisições, limpeza de sessões expiradas e testes automatizados ainda estão pendentes.

Migration: AdicionarSessoes. A configuração Fluent API é descoberta automaticamente pelo DbContext existente.
