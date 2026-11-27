# MiniPay

Aplicação ASP.NET Core MVC para cadastro de clientes, geração de cobranças e pagamentos Pix no Sandbox Juntos Se Faz.

## Tecnologias

- .NET 10 e ASP.NET Core MVC
- Entity Framework Core 10
- SQLite
- Bootstrap e Razor Views
- xUnit com SQLite em memória

## Arquitetura

- `MiniPay.Domain`: entidades e enumerações do negócio.
- `MiniPay.Application`: modelos de entrada, contratos e exceções da aplicação.
- `MiniPay.Infrastructure`: EF Core, SQLite, serviços e adapter do Juntos Se Faz.
- `MiniPay.Web`: interface MVC, API REST e webhook.
- `MiniPay.Tests`: testes automatizados das regras prioritárias.

O fluxo principal é `Controller → contrato da Application → implementação da Infrastructure → SQLite/Juntos Se Faz`.

## Funcionalidades

- Dashboard com valores recebidos e pendentes.
- Cadastro e listagem de clientes.
- Criação, listagem e detalhes de cobranças.
- Criação de pagamento Pix no Sandbox Juntos Se Faz.
- Exibição de QR Code, Pix Copia e Cola e checkout.
- Histórico de pagamentos e eventos.
- API REST de criação e consulta.
- Cenários Sandbox de pagamento pendente, aprovado, recusado e com falha.
- Prevenção persistente de pagamentos ativos duplicados.

## Execução local

Pré-requisito: SDK .NET 10.

```powershell
dotnet tool restore
dotnet restore
dotnet tool run dotnet-ef database update --project .\MiniPay.Infrastructure --startup-project .\MiniPay.Web
dotnet run --project .\MiniPay.Web
```

## Configuração segura do Juntos Se Faz

O .NET não carrega `.env` automaticamente. O arquivo `.env.example` apenas documenta os nomes. Para desenvolvimento, use User Secrets:

```powershell
dotnet user-secrets set "Pagamentos:JuntosSeFaz:TokenAcesso" "SEU_TOKEN" --project .\MiniPay.Web
```

Não coloque credenciais no `appsettings.json`, `.env.example`, README ou Git.

## API

### Criar pagamento Pix

```http
POST /api/pagamentos
Content-Type: application/json

{ "cobrancaId": "00000000-0000-0000-0000-000000000000" }
```

### Consultar

```http
GET /api/pagamentos
GET /api/pagamentos/{id}
```

### Escolher um cenário simulado (opcional)

```powershell
dotnet user-secrets set "Pagamentos:JuntosSeFaz:SituacaoSimulada" "approved" --project .\MiniPay.Web
```

Valores aceitos: `pending`, `approved`, `declined` e `failed`. Remova o segredo para voltar ao cenário padrão pendente.

## Testes

```powershell
dotnet build .\MiniPay.slnx
dotnet test .\MiniPay.slnx
```

Os testes cobrem regras de cliente/cobrança/pagamento e o contrato HTTP do adapter Juntos Se Faz.

## Limitações

- Apenas Pix/Juntos Se Faz está ativo no fluxo principal.
- O Sandbox devolve códigos Pix não pagáveis e não persiste as criações; detalhes em [docs/GATEWAY.md](docs/GATEWAY.md).
- Uma chamada real ainda depende do token fornecido após a ativação da conta Sandbox.
- Autenticação de usuários e deploy não foram implementados.

## Uso de inteligência artificial

ChatGPT/Codex foi utilizado para planejamento da arquitetura, criação das camadas, entidades, persistência, telas MVC, API, adapters de gateway, testes e documentação. As verificações automatizadas executadas estão registradas em `docs/AI-USAGE.md`. A revisão humana permanece responsabilidade do candidato e não é declarada como concluída automaticamente.
