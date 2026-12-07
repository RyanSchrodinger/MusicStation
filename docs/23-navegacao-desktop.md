# Navegação administrativa

O menu lateral pode ser recolhido pelo botão superior. Os ícones permanecem disponíveis com dicas de contexto. O botão Sair também fica no cabeçalho.

Administradores passa a ser um UserControl dentro da janela principal, com o mesmo formulário e endpoints. A autorização continua no servidor. Ao sair do módulo, o controle é descartado e o formulário não permanece na tela.

A comunicação possui abas de conversas e notificações. A atualização existente via SignalR foi preservada. A troca de página retorna a rolagem ao topo e utiliza uma transição de opacidade quando as animações do Windows estão habilitadas.

## Testes manuais

- Entrar como SuperAdministrador, abrir Administradores, cadastrar e paginar.
- Entrar como outro cargo e verificar que o menu Administradores não aparece.
- Recolher e expandir o menu, navegar e encerrar sessão.
- Alternar as abas de comunicação e testar envio e leitura.
- Redimensionar a janela e verificar a legibilidade.

Não há alterações no banco ou dependências novas. A compilação WPF deve ser realizada no Windows.
