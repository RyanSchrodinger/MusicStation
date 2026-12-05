# Controle de contas no Desktop

Selecione uma conta em Gestão de pessoas, informe a justificativa e confirme a ação. A API do patch 016 aplica as permissões, protege contas administrativas e registra a auditoria. A interface não substitui essas validações.

O painel também apresenta barras de proporção de contas ativas e e-mails confirmados, calculadas a partir dos totais reais. Quando não há dados, as barras ficam vazias.

## Testes manuais

- Selecionar uma conta comum ativa e desativá-la; conferir a listagem e a auditoria.
- Reativar a conta e verificar que uma sessão antiga não volta a funcionar.
- Tentar alterar uma conta administrativa e confirmar a recusa da API.
- Tentar enviar sem justificativa e cancelar a confirmação.
- Atualizar o dashboard e conferir as proporções.

Não há alteração de banco nem dependências novas. Comunicação em tempo real permanece pendente.
