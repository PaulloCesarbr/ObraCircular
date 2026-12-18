# ObraCircular API

Marketplace digital para anunciar, negociar e reutilizar materiais excedentes da construção civil. O sistema conecta vendedores, compradores e transportadores, incentivando a economia circular e reduzindo o descarte de materiais que ainda podem ser aproveitados.

## 1. Descrição do projeto

O ObraCircular é uma aplicação monolítica desenvolvida em ASP.NET Core Web API. A API centraliza autenticação, regras de negócio e persistência em MySQL. Uma interface web em HTML, CSS, Bootstrap e JavaScript consome os endpoints REST.

O MVP contempla catálogo de materiais, anúncios, negociação, cadastro de transportadores e solicitação/acompanhamento de fretes. A plataforma não opera frota própria: o comprador pode retirar o material ou contratar transportador parceiro.

## 2. Tecnologias utilizadas

- Linguagem: C#
- Framework: ASP.NET Core Web API (.NET 10)
- Arquitetura: Monólito organizado em camadas
- Banco de dados: MySQL
- ORM: Entity Framework Core / Pomelo
- Autenticação: JWT Bearer
- Documentação: Swagger / Swashbuckle
- Interface: HTML5, CSS3, Bootstrap 5 e JavaScript
- IDE: Visual Studio 2022 ou superior
- Hospedagem prevista: MonsterASP.NET

### Pacotes NuGet solicitados

| Pacote | Versão |
|---|---:|
| Swashbuckle.AspNetCore | 7.0.0 |
| Pomelo.EntityFrameworkCore.MySql | 9.0.0 |
| Microsoft.EntityFrameworkCore.Tools | 9.0.0 |
| Microsoft.EntityFrameworkCore.Design | 9.0.0 |
| Microsoft.AspNetCore.Authentication.JwtBearer | 10.0.0 |

**Compatibilidade:** Pomelo 9.0.0 foi publicado para EF Core 9.0.x e .NET 8.0 ou superior. Por isso, o projeto mantém os componentes EF/Pomelo na linha 9. O pacote JWT foi solicitado na versão 10.0.0 e o projeto está direcionado a .NET 10. Confirme a restauração e compilação dos pacotes no SDK instalado antes de publicar.

## 3. Pré-requisitos

- .NET 10 SDK
- Visual Studio com workload ASP.NET e desenvolvimento Web
- MySQL 8 ou compatível
- Git
- Conta no MonsterASP.NET para publicação

## 4. Instruções de execução local

1. Clone o repositório:

```bash
git clone https://github.com/SEU-USUARIO/ObraCircular.git
cd ObraCircular
```

2. Configure a connection string e a chave JWT por User Secrets (recomendado):

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=obrarcircular;User=root;Password=SUA_SENHA;"
dotnet user-secrets set "Jwt:Key" "CHAVE_SECRETA_COM_PELO_MENOS_32_CARACTERES"
dotnet user-secrets set "Jwt:Issuer" "ObraCircular"
dotnet user-secrets set "Jwt:Audience" "ObraCircular.Client"
```

Não publique senhas, connection strings ou chaves JWT no GitHub.

3. Restaure os pacotes:

```bash
dotnet restore
```

4. Instale a ferramenta EF, se necessário, e crie/aplique a migration:

```bash
dotnet tool install --global dotnet-ef --version 9.0.0
dotnet ef migrations add InitialCreate
dotnet ef database update
```

5. Execute:

```bash
dotnet run
```

6. Acesse a documentação:

- Swagger: `https://localhost:<porta>/swagger`
- Health check: `https://localhost:<porta>/health`
- Interface: `https://localhost:<porta>/`

## 5. Endpoints principais

### Autenticação

| Método | Rota | Acesso |
|---|---|---|
| POST | `/api/auth/registrar` | Público |
| POST | `/api/auth/login` | Público |

Perfis aceitos: `Comprador`, `Vendedor`, `Transportador` e `Administrador`. O cadastro público não deve permitir a criação de Administrador em produção; crie o primeiro administrador por procedimento controlado.

### Materiais

| Método | Rota | Acesso |
|---|---|---|
| GET | `/api/materiais` | Público |
| GET | `/api/materiais/{id}` | Público |
| POST | `/api/materiais` | Administrador |

### Anúncios

| Método | Rota | Acesso |
|---|---|---|
| GET | `/api/anuncios` | Público |
| GET | `/api/anuncios/{id}` | Público |
| POST | `/api/anuncios` | Vendedor/Administrador |
| PUT | `/api/anuncios/{id}` | Proprietário/Administrador |
| DELETE | `/api/anuncios/{id}` | Proprietário/Administrador |

Filtros GET: `?busca=piso&cidade=Salvador`.

### Negociações

| Método | Rota | Acesso |
|---|---|---|
| POST | `/api/negociacoes` | Autenticado |
| GET | `/api/negociacoes/minhas` | Autenticado |

### Transportadores e fretes

| Método | Rota | Acesso |
|---|---|---|
| POST | `/api/transportadores` | Transportador |
| POST | `/api/fretes` | Autenticado |
| GET | `/api/fretes/disponiveis` | Transportador/Administrador |
| POST | `/api/fretes/{id}/aceitar` | Transportador/Administrador |
| PUT | `/api/fretes/{id}/status` | Participante autorizado |
| GET | `/api/fretes/{id}/historico` | Participante/Administrador |

Envie o token no cabeçalho: `Authorization: Bearer SEU_TOKEN`.

## 6. Regras de negócio

- RN01 — E-mail único: não é permitido cadastrar duas contas com o mesmo e-mail.
- RN02 — Senha protegida: senhas são armazenadas por hash, nunca em texto puro.
- RN03 — Autenticação: operações privadas exigem JWT válido.
- RN04 — Perfis: apenas Vendedor/Administrador publica anúncios; apenas Transportador/Administrador aceita fretes.
- RN05 — Propriedade: vendedor só altera ou desativa seus próprios anúncios, salvo Administrador.
- RN06 — Anúncio válido: somente anúncios ativos podem receber solicitações.
- RN07 — Negociação: o vendedor não pode negociar o próprio anúncio; quantidade solicitada não pode superar a disponível.
- RN08 — Frete: solicitação deve referenciar anúncio existente e ativo.
- RN09 — Histórico: alterações de status de frete geram registro de entrega.
- RN10 — Integridade: materiais referenciados por anúncios não podem ser removidos enquanto houver anúncios vinculados.

## 7. Funcionalidades principais

- Cadastro e login com JWT.
- Perfis de comprador, vendedor, transportador e administrador.
- Catálogo de materiais.
- CRUD de anúncios com filtros.
- Solicitações de negociação.
- Cadastro de transportadores e veículos.
- Solicitação, aceite e atualização de fretes.
- Histórico de movimentação.
- Interface web responsiva integrada à API.

## 8. Implantação no MonsterASP.NET

1. Crie o site ASP.NET Core e um banco MySQL no painel MonsterASP.NET.
2. Copie os dados de conexão disponibilizados pelo provedor.
3. Configure as variáveis de ambiente/connection strings no painel, sem gravar segredos no repositório:
   - `ConnectionStrings__DefaultConnection`
   - `Jwt__Key`
   - `Jwt__Issuer`
   - `Jwt__Audience`
   - `ASPNETCORE_ENVIRONMENT=Production`
4. Publique em `Release` pelo perfil Web Deploy do Visual Studio ou pelo fluxo GitHub disponibilizado no painel.
5. Aplique migrations de forma controlada contra o banco de produção (`dotnet ef database update`, a partir de ambiente seguro com acesso à conexão de produção) antes de liberar a API.
6. Verifique `/health`, `/swagger` e os endpoints publicados usando HTTPS.
7. Não habilite `Database:ApplyMigrationsOnStartup` indiscriminadamente em produção; prefira migration controlada e backup anterior.

Documentação do provedor: https://www.monsterasp.net/ e https://help.monsterasp.net/websites/deploy.

## 9. Ambientes

- Desenvolvimento: MySQL local, User Secrets e Swagger local.
- Homologação: banco separado e variáveis próprias.
- Produção: banco MySQL do provedor, HTTPS e segredos configurados no painel.

## 10. Versionamento e entrega

```bash
git init
git add .
git commit -m "feat: estrutura inicial ObraCircular API"
git branch -M main
git remote add origin https://github.com/SEU-USUARIO/ObraCircular.git
git push -u origin main
```

Antes da entrega, substitua os links ilustrativos do GitHub, publique a URL real da API, inclua evidências de funcionamento e confirme a execução em ambiente online.

## 11. Limitações e evolução planejada

Esta entrega é uma base funcional de MVP, não um marketplace financeiro completo. Pagamentos, cálculo automático de frete por distância, upload seguro de imagens, confirmação transacional de pagamento, notificações e validação documental de transportadores são evoluções futuras. O status de frete deve ser refinado com uma máquina de estados e regras de transição antes de operação comercial.
