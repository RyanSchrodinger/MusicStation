# Arquitetura inicial

Proposta técnica a validar na solução existente.

## Projetos

| Projeto | Responsabilidade | Referências propostas |
|---|---|---|
| Domain | Entidades e regras de domínio | Nenhuma |
| Application | Casos de uso e interfaces | Domain |
| Infrastructure | EF Core, Identity, SMTP e persistência | Domain, Application |
| Contracts | Contratos HTTP e DTOs | Nenhuma |
| API | Endpoints e composição de dependências | Application, Infrastructure, Contracts |
| Web | Interface MVC e cliente HTTP | Contracts |
| Desktop | Interface administrativa WPF e cliente HTTP | Contracts |
| Tests | Testes automatizados | Domain, Application |

## Integração
Web, Desktop e Android consomem a API por HTTPS. A API acessa Azure SQL por meio da infraestrutura. O Android terá modelos equivalentes aos contratos JSON, sem referência direta a bibliotecas .NET.

## Segurança
Identity centralizado; autorização no servidor; segredos fora do Git; nenhuma credencial de banco distribuída aos clientes. Cookies na Web e estratégia de tokens para os clientes nativos serão detalhados na implementação.

## Decisões pendentes
Versão do .NET, estratégia de tokens, armazenamento de mídias, hospedagem, estrutura física das pastas e tecnologia de comunicação em tempo real.
