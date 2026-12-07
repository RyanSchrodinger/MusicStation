# Refinamento das tabelas e comunicação

Os estilos de DataGrid, cabeçalho, célula e linha foram centralizados em Recursos/Tema.xaml. As tabelas usam seleção por linha, destaque de foco visual, altura mínima de 54 pixels e texto truncado com tooltip. A ordenação local foi desabilitada porque os registros são paginados no servidor.

O status das contas e a confirmação de e-mail são apresentados por texto e cor, sem caixas de seleção que possam sugerir edição direta. A busca de pessoas ocupa uma única linha. No chat, mensagens próprias ficam à direita e mensagens recebidas à esquerda.

## Testes manuais

- Abrir pessoas, profissionais, empresas, auditoria e administradores. Verificar seleção, paginação, rolagem horizontal e legibilidade.
- Ativar e desativar uma conta de teste e conferir o selo após atualizar.
- Abrir uma conversa e conferir o alinhamento das mensagens enviadas e recebidas.
- Redimensionar a janela e verificar acesso aos controles.

Sem alteração de banco, API ou dependências. Gráficos históricos, filtros de auditoria e preferências permanecem pendentes.
