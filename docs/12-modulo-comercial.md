# Módulo comercial

Modelagem inicial de contratações, orçamentos, pedidos, itens, locações e pagamentos simulados.
As configurações são descobertas por ApplyConfigurationsFromAssembly. O acesso pode utilizar Set<T>().

Regras a implementar nos serviços: validar propriedade e perfis aprovados, calcular valores no servidor, controlar estoque e disponibilidade em transações, validar transições de status e impedir pagamentos duplicados. Um pagamento simulado referencia exatamente uma operação. Nenhum dado real de cartão deve ser coletado.

Esta etapa não disponibiliza endpoints comerciais nem executa pagamentos.
