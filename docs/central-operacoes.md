# Central de operações administrativas

Consulta paginada (20 registros) de profissionais, empresas, serviços, instrumentos, locações, contratações, pedidos e pagamentos simulados. A pesquisa aceita identificador e, quando existente, nome. A API aplica as políticas existentes de verificação, moderação e financeiro. SuperAdministrador pode consultar todos os módulos.

Não há alteração de banco ou migration. As consultas são somente leitura. A verificação de profissionais e empresas continua nas telas existentes. Valores e quantidades não aplicáveis aparecem como zero; o valor de pedidos não representa seu total. Os pagamentos são simulados. A janela de detalhes apresenta os dados da linha, não o histórico completo.

Teste: execute API e Desktop, entre como SuperAdministrador, abra Central de operações, selecione cada módulo, pesquise, navegue e confira detalhes. Teste também com os cargos Verificacao, Moderacao e Financeiro e confirme que endpoints de outros cargos retornam 403.

## Indicadores comerciais (033)
A central oferece indicadores para Financeiro e SuperAdministrador. Os totais abrangem todos os registros; pendentes somam locações, contratações e pedidos pendentes. O valor aprovado soma registros de pagamento simulado aprovados, não receita contábil. Consultas independentes podem refletir instantes diferentes. Teste com banco vazio, registros de teste e cargo sem permissão (403). Não há migration.
