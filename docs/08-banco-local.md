# Banco de dados local e inicialização

Utilizar SQL Server Express com autenticação Windows e User Secrets no projeto API.
Criar e aplicar a migration CriacaoInicial com EF Core 10 antes de inicializar cargos.
A inicialização é explícita, em desenvolvimento, com `--inicializar-banco`.
Configurar SuperAdministrador:Nome, NomeUsuario, Email e Senha via User Secrets.
Usar um nome de usuário não reservado e senha forte de pelo menos 12 caracteres.
A conta inicial é provisionada pelo operador local e marcada como confirmada; isso não comprova posse do e-mail. Contas públicas deverão confirmar o e-mail normalmente.
A inicialização não promove contas existentes nem redefine senhas. Executar apenas uma instância do inicializador por vez.
Remover os segredos do administrador após a criação. Não publicar credenciais ou usar esta rotina em produção.
