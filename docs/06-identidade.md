# Estrutura inicial de identidade

A API centraliza o Identity e o acesso ao SQL Server. O domínio não depende do Identity.

- Usuario: conta central com identificador Guid, e-mail único, nome público único e estado ativo.
- Cliente: perfil associado à conta por chave primária e estrangeira compartilhada.
- A confirmação de e-mail é independente do estado ativo e da futura verificação profissional.
- Nomes de usuário: 3 a 30 caracteres ASCII (letras, números, ponto e underline), sem nomes reservados.
- Senha mínima de 12 caracteres; bloqueio configurado para cinco falhas e 15 minutos. A aplicação futura deverá aplicar essas regras ao autenticar.
- O próximo módulo de autenticação deverá verificar Ativo e EmailConfirmed e implementar login por e-mail ou nome de usuário.
- Confirmação por código de seis dígitos, SMTP, cargos específicos, perfis adicionais e tokens de sessão serão implementados em etapas posteriores.

## Configuração local

A conexão MusicStation deve ser configurada por User Secrets na API ou pela variável ConnectionStrings__MusicStation. Nunca salvar credenciais no Git. Nenhuma migration ou criação automática de banco é executada nesta etapa.
