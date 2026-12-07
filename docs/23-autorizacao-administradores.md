# Erro HTTP 403 no cadastro de administradores

O JWT emitido não contém claims de cargo. A exigência adicional Authorize(Roles) rejeitava inclusive o SuperAdministrador. A política GerenciarAdministradores já consulta o Identity no banco, exige conta ativa, confirmada e não bloqueada e é exclusiva do SuperAdministrador. Removemos apenas a exigência redundante, preservando a política.

Reinicie a API e teste a listagem e o cadastro com o SuperAdministrador. Uma conta de Suporte deve continuar recebendo HTTP 403. Não é necessária migration.
