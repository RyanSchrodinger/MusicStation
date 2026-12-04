# Seguranca da conta - etapa 006 parcial

Configure Smtp:Host, Smtp:Porta, Smtp:Remetente, Smtp:Usuario e Smtp:Senha por User Secrets. SMTP STARTTLS, porta 587 por padrao.

Endpoints POST /api/seguranca-conta/solicitar-confirmacao e solicitar-recuperacao recebem email. Confirmar recebe email e token; redefinir-senha recebe email, token e novaSenha. Tokens do Identity expiram em 30 minutos. Nao registrar tokens ou senhas em logs. Nao ha migration.

Limites: tokens longos, nao codigos de seis digitos; envio sincrono pode revelar existencia da conta por tempo ou falha SMTP. Limitacao por IP local, nao distribuida. Cadastro nao dispara envio automaticamente. Auditoria, perfis, testes e protecao por conta ainda pendentes. Somente desenvolvimento local.
