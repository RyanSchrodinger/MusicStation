# Diagnóstico do cadastro de administradores

O formulário limpava a senha antes da resposta HTTP e descartava os detalhes de erro com EnsureSuccessStatusCode. A correção preserva todos os campos enquanto a tela permanece aberta, valida os dados localmente, mostra mensagens HTTP 400/409 e distingue 401/403. Após sucesso confirmado, limpa os campos e recarrega a lista. Se a recarga falhar, não recomenda repetir o cadastro.

A senha permanece apenas no PasswordBox durante a tentativa; não é gravada em disco. Ao sair da tela, o controle é descartado pela navegação existente.

## Testes manuais

- Tentar usuário duplicado e conferir mensagem e campos preservados.
- Tentar senha incompatível com a política Identity.
- Cadastrar com usuário e e-mail únicos; conferir lista e auditoria.
- Confirmar o e-mail pelos endpoints existentes antes de entrar.
- Se houver HTTP 500, consultar a exceção no terminal da API; não compartilhar senhas ou tokens.

Não foi possível reproduzir o erro de execução neste ambiente. Nenhuma alteração de banco ou autorização foi realizada.
