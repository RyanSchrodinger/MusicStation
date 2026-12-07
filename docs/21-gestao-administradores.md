# Gestão de administradores

O menu Administradores abre uma janela de cadastro e listagem paginada. Somente o SuperAdministrador pode acessar os endpoints GET e POST /api/administracao/administradores. A criação utiliza Identity, atribui um cargo não privilegiado e registra auditoria em uma transação. Não permite criar outro SuperAdministrador.

A conta nasce com e-mail não confirmado. Solicitar confirmação via POST /api/seguranca-conta/solicitar-confirmacao com JSON contendo email; confirmar via POST /api/seguranca-conta/confirmar com email e token recebido. SMTP precisa estar configurado. Não compartilhar senhas em logs ou commits.

Testar cadastro, duplicidade de e-mail, senha inválida, acesso sem permissão, confirmação e login em outra instância do Desktop. Não exige migration. Edição, permissões individuais e desativação de administradores ainda não fazem parte deste pacote.
