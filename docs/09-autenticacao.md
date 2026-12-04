# Autenticação — etapa 005A

Instale Microsoft.AspNetCore.Authentication.JwtBearer 10.0.11 na API. Configure Jwt:Chave com 32 bytes aleatórios em Base64 via User Secrets. Nunca versione a chave.

POST /api/autenticacao/cadastro: nome, nomeUsuario, email, senha. Cria usuário e cliente em uma gravação EF. E-mail permanece não confirmado.

POST /api/autenticacao/login: identificador, senha. Retorna accessToken, expiraEmUtc e conta. Use o SuperAdministrador existente para testar.

GET /api/autenticacao/me: Authorization: Bearer TOKEN. A API verifica a situação atual da conta. Cargos são consultados no banco; não são usados como autorização a partir do token.

JWT HS256, duração de 15 minutos. Sem refresh token nesta etapa. Confirmação de e-mail, limitação de requisições e testes automatizados ficam pendentes. Não publicar esta etapa em produção. Não há alteração de esquema nem migration.
