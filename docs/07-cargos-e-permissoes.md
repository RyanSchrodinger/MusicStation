# Cargos e permissões

A API aplica políticas de autorização por operação. Cargos e permissões são consultados no banco a cada avaliação, sem confiar em permissões enviadas pelo cliente.

| Cargo | Permissões padrão (além de acessar a administração) |
|---|---|
| SuperAdministrador | Todas |
| Suporte | Atender suporte |
| Financeiro | Consultar financeiro |
| Moderacao | Moderar conteúdo |
| Verificacao | Verificar profissionais e empresas |
| GestaoPessoas | Gerenciar usuários comuns |

Permissões adicionais usam claims individuais do Identity com tipo `permissao`. Apenas contas administrativas ativas, confirmadas e não bloqueadas podem utilizá-las. Gerenciar administradores, conceder permissões e consultar auditoria são exclusivos do SuperAdministrador. A remoção de um cargo não remove automaticamente claims individuais; o futuro caso de uso de gestão deverá tratar isso e registrar auditoria.

Os endpoints administrativos deverão usar `[Authorize(Policy = PermissoesSistema.VerificarProfissionais)]`, por exemplo. O futuro esquema de autenticação deverá fornecer o identificador Identity no claim configurado em `IdentityOptions.ClaimsIdentity.UserIdClaimType` (por padrão NameIdentifier). Não há endpoints administrativos nem emissão de tokens neste patch.

`InicializadorCargos` cria os cargos de forma idempotente após a migration, quando invocado explicitamente. Não é executado automaticamente neste patch. A criação do primeiro superadministrador ficará para o próximo passo, com credenciais externas ao Git, execução administrativa explícita e proteção contra promoção de contas existentes. Nenhuma conta privilegiada é criada agora.

A gestão de permissões, a proteção do último superadministrador e a auditoria serão implementadas antes de disponibilizar endpoints de administração. Não há alteração no esquema do Identity neste patch.
