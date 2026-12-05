# Verificacao administrativa e auditoria

Rotas GET e PUT em /api/administracao/verificacao/profissionais e /empresas (PUT exige id). Corpo: {"aprovar":true,"justificativa":""}. Rejeicao exige justificativa. Apenas perfis pendentes podem receber decisao; autoaprovacao e autorrejeicao sao proibidas. GET /api/administracao/verificacao/auditoria exige permissao propria. Listagens paginadas em 20 registros. Decisao e registro sao persistidos juntos. Nao existem endpoints de alteracao ou exclusao de auditoria.

Migration: AdicionarAuditoria. Pendencias: controle de concorrencia das decisoes e edicoes de perfil, documentos de verificacao, auditoria das demais operacoes, extracao da logica do controller e testes. Auditoria nao e inviolavel contra acesso direto ao banco.
