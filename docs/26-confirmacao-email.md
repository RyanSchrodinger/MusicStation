# Confirmação de e-mail por código

O cadastro administrativo e o reenvio usam o mesmo serviço. Na tela de login, abra Confirmar meu e-mail. Informe o endereço e o código recebido. O endpoint confirmar recebe email e codigo; tokens antigos de confirmação não são aceitos. Recuperação de senha mantém seu contrato anterior.

O código é aleatório, protegido pelo Data Protection e armazenado na tabela de tokens existente do Identity. Expira em dez minutos, aceita cinco tentativas incorretas e é substituído no reenvio, permitido após um minuto. Não há migration. A limitação por IP é de cinco requisições por minuto para os endpoints de segurança. Preserve as chaves Data Protection entre reinícios e instâncias; configure armazenamento compartilhado antes de publicar.

Teste cadastro, reenvio após um minuto, código incorreto, cinco falhas, código anterior após reenvio, confirmação válida e reutilização. Verifique também a recuperação de senha. Se SMTP falhar, aguarde um minuto para solicitar novamente. A resposta pública de solicitação não comprova entrega.
