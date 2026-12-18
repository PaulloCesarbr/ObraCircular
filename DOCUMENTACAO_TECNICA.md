# Documentação Técnica — ObraCircular

## Arquitetura

Aplicação monolítica ASP.NET Core Web API organizada em Controllers, DTOs, Models, Services, Repositories e Data. O front-end estático em `wwwroot` consome a API por HTTP/JSON. Não há microserviços.

## Persistência

Entity Framework Core com provedor Pomelo para MySQL. `ApplicationDbContext` declara os DbSets e relacionamentos. As alterações de esquema são controladas por migrations.

## Segurança

JWT Bearer com validação de emissor, audiência, assinatura e expiração. Senhas são derivadas usando `PasswordHasher<T>`. Perfis são representados por claims de função. Segredos devem ser configurados por User Secrets localmente e variáveis de ambiente em hospedagem.

## HTTP

- GET: consulta.
- POST: criação/solicitação.
- PUT: atualização.
- DELETE: desativação lógica de anúncio.
- 200: consulta/ação concluída.
- 201: recurso criado.
- 204: atualização/exclusão sem corpo.
- 400: dados ou regra de negócio inválidos.
- 401: ausência ou invalidade de autenticação.
- 403: usuário autenticado sem permissão.
- 404: recurso inexistente.
- 409: conflito, como e-mail duplicado.

## Configuração de produção

O banco de produção deve ser separado do banco local. Configure `ConnectionStrings__DefaultConnection`, `Jwt__Key`, `Jwt__Issuer` e `Jwt__Audience` no painel MonsterASP.NET. Não inclua valores reais em `appsettings.json`, Git ou README.

## Observações de endurecimento antes de uso comercial

A implementação entregue é uma base acadêmica/MVP. Antes de operação real, completar: limitação de tentativas de login, política de CORS por domínio, validação de transições de status, autorização granular em todas as consultas, fluxo de aprovação de transportadores, política de upload e armazenamento de imagens, logs estruturados, testes automatizados, backup/restore e revisão de LGPD.
