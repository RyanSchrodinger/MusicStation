# Comunicação e interação

Modelagem de conversas privadas, mensagens, notificações, publicações, comentários, curtidas, denúncias e avaliações. As configurações são descobertas automaticamente pelo DbContext; utilize Set<T>().

## Regras para os futuros serviços

- Ordenar os identificadores dos participantes antes de criar uma conversa, evitando duplicatas invertidas; apenas participantes podem consultar ou enviar mensagens.
- Notificações são criadas pelo servidor e somente o destinatário pode consultá-las ou marcá-las como lidas.
- Publicações e comentários ocultos não aparecem nas consultas públicas; moderadores autorizados podem decidir denúncias e registrar auditoria.
- Uma curtida por usuário e publicação.
- Avaliações exigem operação concluída e autoria do cliente da operação; o profissional ou empresa avaliado é derivado da contratação ou pedido. Notas de 1 a 5.
- Paginar consultas e limitar frequência de envio. Não expor dados privados dos usuários.

Esta etapa entrega somente entidades e persistência. Endpoints, SignalR, regras de autorização e interface ainda precisam ser implementados. Avaliações de locações ficam para uma etapa posterior.
