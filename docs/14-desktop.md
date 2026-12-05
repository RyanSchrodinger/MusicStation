# Desktop administrativo

No App.xaml, altere StartupUri="MainWindow.xaml" para StartupUri="PainelAdministrativo.xaml".
Execute a API com o perfil https (porta 7011). O certificado de desenvolvimento deve ser confiável no Windows.
O painel utiliza autenticação real e mantém o token somente em memória. Os menus são estruturas de navegação, ainda sem operações administrativas. A renovação automática da sessão e os indicadores reais ficam para a próxima etapa. A autorização efetiva das operações deve permanecer na API.
