# Endpoints do catalogo

Rotas em /api/catalogo. Cadastro e edicao de profissional e empresa retornam o perfil ao estado pendente. Publicacao exige aprovacao. Convites de banda exigem aceite do convidado. Busca publica de servicos usa paginas de 20 registros e exclui contas inativas e perfis nao aprovados.

Este incremento usa DbContext no controller como solucao provisoria; extrair para Application/Infrastructure antes da consolidacao. Aprovacao administrativa com justificativa e auditoria, CRUD restante, upload de midia e testes ainda pendentes. Nenhuma migration nova.
