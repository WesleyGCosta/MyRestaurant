# my-restaurant

API REST para gerenciar um restaurante de pequeno porte: produtos, mesas, caixa, pedidos e pagamentos (incluindo cobranças Pix por meio de um gateway de pagamento real).

Construída com **.NET**, **Clean Architecture** e princípios de **Clean Code**, aplicando padrões de projeto documentados abaixo.

## Funcionalidades

- Autenticação com JWT e perfis de acesso (somente o administrador cadastra novos usuários)
- Gestão de produtos (cadastro, edição, ativação e desativação)
- Gestão de mesas
- Controle de caixa (abertura e fechamento)
- Pedidos com vários itens, criados apenas com o caixa aberto
- Pagamento em dinheiro, Pix, cartão de débito ou cartão de crédito
- Geração de cobrança Pix pela API do Mercado Pago
- Documentação interativa da API (OpenAPI + Scalar)

## Tecnologias

| Área | Tecnologia |
|---|---|
| Linguagem / framework | C#, ASP.NET Core (controllers) |
| Banco de dados | PostgreSQL + Entity Framework Core |
| Autenticação | ASP.NET Core Identity + JWT |
| Documentação | OpenAPI + Scalar |
| Infraestrutura | Docker e docker-compose (API, PostgreSQL, pgAdmin) |

## Arquitetura

A solução segue a Clean Architecture. As dependências sempre apontam para dentro.

```
Api  ──►  Application  ──►  Domain
              ▲
Infra  ───────┘
```

| Projeto | Responsabilidade |
|---|---|
| `Domain` | Entidades, objetos de valor, enums, regras de domínio, builders e strategies de pagamento. Não depende de nenhuma outra camada. |
| `Application` | Casos de uso (services), requests/responses, `Result<T>` e as interfaces implementadas pela infraestrutura. |
| `Infra` | EF Core, repositórios, Unit of Work, Identity e integrações externas. |
| `Api` | Controllers, injeção de dependência e inicialização da aplicação. |
| `Tests` | Testes automatizados. |

## Padrões de projeto

| Padrão | Tipo | Onde | Objetivo |
|---|---|---|---|
| **Builder** | Criacional | `Domain/Builders` | Monta o `Order` passo a passo (mesa e itens) e impede pedido sem itens. |
| **Strategy** | Comportamental | `Domain/Strategies` | Cada forma de pagamento tem a sua regra (dinheiro calcula troco, Pix e cartões exigem o valor exato). Uma nova forma é uma nova classe, sem alterar o código existente. |
| **Adapter** | Estrutural | `Infra/Gateways/MercadoPago` | Adapta a API do Mercado Pago para a interface `IPixGateway` usada pela aplicação. Trocar de gateway afeta apenas a camada de infraestrutura. |

Outras práticas: Repository + Unit of Work, padrão Result para falhas esperadas e injeção de dependência em toda a aplicação.

## Como executar

### Requisitos

- [Docker](https://www.docker.com/) e docker-compose
- [.NET SDK](https://dotnet.microsoft.com/download) (somente para executar fora do Docker)

### Executando com Docker

```bash
git clone https://github.com/<seu-usuario>/my-restaurant.git
cd my-restaurant

cp .env.example .env
# edite o .env e preencha os valores

docker compose up -d --build
```

No ambiente de desenvolvimento, a API aplica as migrations e cria o usuário administrador automaticamente ao iniciar.

A documentação da API é servida pelo Scalar em `/scalar`. Consulte o `docker-compose.yml` para ver a porta exposta pela API.

## Configuração

Todas as configurações são lidas do arquivo `.env` (veja o `.env.example`).

| Variável | Descrição |
|---|---|
| `POSTGRES_USER`, `POSTGRES_PASSWORD`, `POSTGRES_DB` | Credenciais do banco de dados |
| `PGADMIN_DEFAULT_EMAIL`, `PGADMIN_DEFAULT_PASSWORD` | Login do pgAdmin |
| `JWT_KEY`, `JWT_ISSUER`, `JWT_AUDIENCE`, `JWT_EXPIRATION_IN_MINUTES` | Geração do token |
| `ADMINSEED_EMAIL`, `ADMINSEED_PASSWORD` | Usuário administrador inicial |
| `MERCADOPAGO_BASE_URL`, `MERCADOPAGO_ACCESS_TOKEN`, `MERCADOPAGO_PAYER_EMAIL` | Integração com o Mercado Pago |
| `CORS_ORIGIN` | Origem permitida para o front-end |

> Nunca versione o arquivo `.env`. Durante o desenvolvimento, use as credenciais de teste da sua conta de desenvolvedor do Mercado Pago.

## Endpoints

| Recurso | Rota |
|---|---|
| Autenticação | `POST /api/auth/login`, `POST /api/auth/register` (admin) |
| Produtos | `GET`, `POST`, `PUT`, `PATCH` em `/api/products` |
| Mesas | `GET`, `POST`, `PUT`, `DELETE` em `/api/tables` |
| Caixa | `POST /api/cash-sessions/open`, `PUT /api/cash-sessions/close` |
| Pedidos | `POST /api/orders/create` |
| Pagamentos | `POST /api/payments/pix/{idOrder}` (gera a cobrança Pix), `POST /api/payments` (registra o pagamento) |

Todas as rotas, exceto o login, exigem um token `Bearer`.

### Fluxo de pagamento

1. Crie um pedido com `POST /api/orders/create`.
2. Para Pix, solicite a cobrança com `POST /api/payments/pix/{idOrder}`. A resposta traz o código "copia e cola".
3. Registre o pagamento com `POST /api/payments`, informando a forma de pagamento e o valor recebido. A resposta devolve o total e o troco.

## Status do projeto

Em desenvolvimento. O front-end (Angular) fica em um repositório separado.
