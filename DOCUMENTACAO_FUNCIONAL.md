# Documentação Funcional — ObraCircular

## 1. Objetivo do sistema

O ObraCircular tem como objetivo conectar pessoas e empresas que possuem materiais excedentes de construção civil a compradores interessados em reutilizá-los. A solução promove economia circular, reduz desperdício e facilita a negociação e a organização do transporte.

## 2. Regras de negócio

**RN01 — Cadastro único:** cada usuário deve possuir e-mail exclusivo.

**RN02 — Autenticação obrigatória:** rotas de negociação e logística exigem token JWT válido.

**RN03 — Controle por perfil:** compradores solicitam negociações e fretes; vendedores gerenciam seus anúncios; transportadores aceitam serviços; administradores possuem permissões administrativas.

**RN04 — Propriedade do anúncio:** somente o vendedor responsável ou administrador pode alterar ou desativar o anúncio.

**RN05 — Disponibilidade:** anúncios inativos, vendidos ou reservados não devem ser tratados como anúncios ativos para novas solicitações.

**RN06 — Quantidade:** a quantidade solicitada em uma negociação não pode superar a quantidade anunciada.

**RN07 — Logística compartilhada:** o ObraCircular intermedeia a solicitação e o contato logístico; não mantém frota própria no MVP. A retirada pode ser feita pelo comprador, pelo vendedor ou por transportador parceiro.

**RN08 — Transportador ativo:** somente transportador com cadastro ativo pode aceitar frete.

**RN09 — Histórico:** mudanças de situação do frete devem ser registradas com data e observação.

**RN10 — Privacidade:** dados pessoais devem ser tratados conforme a LGPD e exibidos apenas a usuários autorizados.

## 3. Funcionalidades principais

### Gestão de acesso
Cadastro, autenticação e emissão de token JWT com perfil do usuário.

### Catálogo
Consulta de materiais e anúncios ativos, com filtros por termo e cidade.

### Gestão de anúncios
Vendedores publicam, atualizam e desativam anúncios. O sistema registra preço, quantidade, unidade, condição, cidade e material.

### Negociação
Compradores enviam solicitações de compra, doação ou troca, respeitando a disponibilidade anunciada.

### Logística
Compradores solicitam frete. Transportadores cadastrados consultam solicitações e aceitam serviços. Os participantes autorizados atualizam o status e consultam o histórico.

## 4. Fluxo logístico

1. O comprador localiza um anúncio ativo.
2. O comprador combina a negociação com o vendedor.
3. Caso necessite, registra uma solicitação de frete com origem e destino.
4. Um transportador parceiro consulta os fretes disponíveis e aceita a solicitação.
5. O transportador e as partes combinam coleta e entrega.
6. Os status são atualizados na API.
7. A entrega concluída fica registrada no histórico.

## 5. Perfis de usuário

- Comprador: consulta anúncios, solicita negociação e frete.
- Vendedor: publica e administra seus próprios anúncios.
- Transportador: cadastra dados de transporte e aceita fretes.
- Administrador: mantém cadastros e realiza ações administrativas.

## 6. Escopo do MVP

Incluído: autenticação, catálogo, CRUD de anúncios, negociações básicas, cadastro de transportador, solicitação e histórico de frete.

Fora do escopo inicial: pagamento integrado, cálculo automático de rota/frete, rastreamento GPS em tempo real, aplicativo móvel e frota própria.
