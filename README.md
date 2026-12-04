# Raízes do Nordeste - API Back-End

API REST em C# (.NET 10) para uma rede de lanchonetes nordestinas em expansão (matriz + unidades/franquias),
com pedidos multicanal, estoque por unidade, pagamento simulado (mock), fidelização com consentimento (LGPD)
e auditoria de ações sensíveis.

> Projeto acadêmico — Projeto Multidisciplinar, Trilha Back-End (UNINTER).

## Tecnologias

| Item | Escolha |
|---|---|
| Plataforma | .NET 10 (SDK 10.0.x) |
| API | ASP.NET Core Web API (Controllers) |
| Banco de dados | SQLite (arquivo `raizes.db`, sem servidor externo) |
| ORM / Migrations | Entity Framework Core 10 |
| Autenticação | ASP.NET Core Identity (hash de senha) + JWT Bearer com perfis |
| Documentação | Swagger / OpenAPI (Swashbuckle) |
| Testes | xUnit + Moq; coleção Postman (em `docs/`) |

## Arquitetura

```
RaizesDoNordeste.Domain          Entidades, enums e contratos de repositório
RaizesDoNordeste.Application     Serviços (casos de uso), DTOs, perfis, configurações
RaizesDoNordeste.Infrastructure  DbContext, migrations, seed e repositórios (EF Core)
RaizesDoNordeste.API             Controllers, middleware de erro, autenticação, Swagger
RaizesDoNordeste.Tests           Testes unitários
```

Dependências: `API → Application → Domain`; `Infrastructure` implementa os contratos do `Domain`.

## Como executar

Pré-requisito: [.NET 10 SDK](https://dotnet.microsoft.com/download) (`dotnet --version`).

```bash
git clone https://github.com/cauevinnicius/Projeto-Raizes.git
cd Projeto-Raizes

dotnet tool restore      # ferramenta dotnet-ef (versão fixada no repositório)
dotnet restore
dotnet build
dotnet test
dotnet run --project RaizesDoNordeste.API --launch-profile http
```

Ao iniciar, a API aplica as **migrations** e o **seed** automaticamente (cria `raizes.db` com unidades,
produtos, estoque e usuários de teste).

| Recurso | URL |
|---|---|
| Swagger UI | http://localhost:5198/swagger |
| Health check | http://localhost:5198/health |
| HTTPS (perfil `https`) | https://localhost:7153 |

### Configuração

As configurações ficam em `RaizesDoNordeste.API/appsettings*.json` e podem ser sobrescritas por variáveis
de ambiente (veja `.env.example`). Em **Development** já existe uma chave JWT de desenvolvimento; em outros
ambientes defina `Jwt__Secret` (mínimo 32 caracteres).

### Migrations (opcional)

```bash
dotnet ef migrations add NomeDaMigration -p RaizesDoNordeste.Infrastructure -s RaizesDoNordeste.API -o Migrations
dotnet ef database update -p RaizesDoNordeste.Infrastructure -s RaizesDoNordeste.API
```

## Usuários de teste (Development)

| Perfil | Email | Senha |
|---|---|---|
| Admin | admin@raizes.com | Admin@123 |
| Gerente | gerente@raizes.com | Gerente@123 |
| Atendente | atendente@raizes.com | Atendente@123 |
| Cliente | cliente@raizes.com | Cliente@123 |

Para usar no Swagger: faça `POST /api/auth/login`, copie o `token` e clique em **Authorize**.

## Endpoints implementados

| Método | Rota | Acesso | Descrição |
|---|---|---|---|
| POST | `/api/auth/register` | Público | Cadastra usuário (perfil Cliente) |
| POST | `/api/auth/login` | Público | Autentica e retorna token JWT |
| GET | `/api/auth/me` | Autenticado | Dados do usuário do token |
| GET | `/api/unidades?page=1&limit=10` | Público | Lista unidades ativas (paginado) |
| GET | `/api/unidades/{id}` | Público | Detalhe da unidade |
| POST | `/api/unidades` | Admin | Cadastra unidade |
| PUT | `/api/unidades/{id}` | Admin, Gerente | Atualiza unidade (inclusive ativar/desativar) |
| GET | `/api/unidades/{id}/produtos?page=1&limit=10` | Público | Cardápio da unidade, com estoque e disponibilidade |
| POST | `/api/unidades/{id}/produtos` | Admin, Gerente | Cadastra produto com estoque inicial |
| GET | `/api/produtos/{id}` | Público | Detalhe do produto |
| PUT | `/api/produtos/{id}` | Admin, Gerente | Atualiza preço, descrição e disponibilidade |
| POST | `/api/pedidos` | Autenticado | Cria pedido (`canalPedido` obrigatório) e reserva estoque |
| GET | `/api/pedidos?canalPedido=APP&status=...&unidadeId=...&page=1&limit=10` | Autenticado | Lista pedidos com filtros (cliente vê só os próprios) |
| GET | `/api/pedidos/{id}` | Autenticado | Detalhe do pedido (cliente só acessa os próprios) |
| POST | `/api/pagamentos` | Autenticado | Paga o pedido pelo gateway simulado |
| GET | `/api/pagamentos/pedido/{pedidoId}` | Autenticado | Consulta o pagamento de um pedido |
| GET | `/health` | Público | Verificação de saúde da API |

### Regras de negócio implementadas

- **Formato da unidade**: `CozinhaCompleta` ou `Reduzido`. Unidades reduzidas aceitam no máximo 15 produtos ativos.
- **Cardápio por unidade**: cada unidade tem seus próprios produtos e preços (variações regionais).
- **Disponibilidade**: um produto só aparece como `disponivel` se estiver ativo e tiver estoque na unidade.
- **Produtos sazonais**: são desativados (`ativo: false`) fora de época, preservando o histórico de pedidos.
- **Unicidade**: nome de unidade único na rede; nome de produto único dentro da unidade (409).
- **Paginação**: `page` ≥ 1 e `limit` entre 1 e 100; valores fora disso retornam 400.
- **Multicanalidade**: `canalPedido` (`APP`, `TOTEM`, `BALCAO`, `PICKUP`, `WEB`) é obrigatório na criação
  e pode ser usado como filtro na listagem; ausente ou inválido retorna 400 com os valores aceitos.
- **Preço calculado no servidor**: o cliente envia apenas produto e quantidade; o preço vem do cardápio da
  unidade e fica registrado no item (histórico preservado mesmo se o preço mudar depois).
- **Reserva de estoque**: ao criar o pedido o estoque é baixado na mesma transação. A baixa usa um `UPDATE`
  condicional (`WHERE Quantidade >= x`), evitando vender acima do estoque com pedidos simultâneos.
  Estoque insuficiente retorna 409 e nada é alterado.
- **Status inicial**: todo pedido nasce como `AguardandoPagamento`.
  Ciclo: `AguardandoPagamento → Pago → EmPreparo → Pronto → Entregue` (alternativos: `PagamentoRecusado`, `Cancelado`).
- **Privacidade**: clientes só listam e consultam os próprios pedidos (pedido de terceiros retorna 404).

### Pagamento simulado (mock)

Nenhuma cobrança real é feita. O gateway externo é simulado e o resultado depende do `tokenPagamento`:

| tokenPagamento | Resultado | Status do pedido |
|---|---|---|
| qualquer outro (ou PIX sem token) | Aprovado (201) | `Pago` |
| `tok_recusado` | Recusado (201) — estoque é devolvido | `PagamentoRecusado` |
| `tok_indisponivel` | Gateway fora do ar (503) | continua `AguardandoPagamento` |
| `tok_lento` | Gateway não responde a tempo (503) | continua `AguardandoPagamento` |

- **Formas**: `PIX`, `CREDITO`, `DEBITO`. Cartão exige `tokenPagamento`: a API nunca recebe o número do cartão.
- **Timeout e nova tentativa**: cada chamada ao gateway espera no máximo 3 s e é repetida 1 vez em caso de
  falha de comunicação (configurável em `Pagamento` no `appsettings.json`). Se ainda falhar, retorna 503 e o
  cliente pode tentar de novo depois.
- **Idempotência**: se o pedido já tem pagamento aprovado ou recusado, repetir a chamada devolve o mesmo
  resultado (200) sem chamar o gateway de novo — o cliente nunca é cobrado duas vezes.

A lista é atualizada a cada etapa; a documentação completa (exemplos e status codes) está no Swagger.

## Padrão de erro

Todas as falhas retornam o mesmo formato:

```json
{
  "error": "ValidationError",
  "message": "Um ou mais campos são inválidos.",
  "details": { "Email": ["Email em formato inválido"] },
  "timestamp": "2026-12-04T13:24:55Z",
  "path": "/api/auth/register",
  "requestId": "0HNQI17TPUMAR:00000001"
}
```

| Status | `error` | Quando |
|---|---|---|
| 400 | ValidationError | Campo ausente ou em formato inválido |
| 401 | UnauthorizedError | Token ausente/inválido ou credenciais incorretas |
| 403 | ForbiddenError | Perfil sem permissão para o recurso |
| 404 | NotFoundError | Recurso inexistente |
| 409 | ConflictError | Conflito de regra (ex.: e-mail já cadastrado) |
| 503 | ServiceUnavailableError | Gateway de pagamento indisponível |
| 500 | InternalServerError | Erro inesperado (sem detalhes internos) |

## Segurança e LGPD

- Senhas armazenadas apenas como hash (ASP.NET Core Identity / PBKDF2).
- Token JWT assinado (HS256) com validação de emissor, público e expiração; perfis enviados como claims.
- Chave de produção fora do código (variável de ambiente).
- Logs não registram e-mail em tentativas de login (minimização de dados pessoais).
