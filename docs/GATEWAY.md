# Integração Juntos Se Faz

## Ambiente confirmado

- Cadastro Sandbox: <https://www.juntosefaz.com.br/gateway/conta?tab=cadastro>
- Documentação oficial: <https://www.juntosefaz.com.br/gateway/docs>
- Base URL: `https://www.juntosefaz.com.br/gateway/api/v1/`
- Autenticação: `Authorization: Bearer SEU_TOKEN`
- Limite informado: 120 requisições por minuto por IP.

O token de staging é disponibilizado depois da criação e ativação da conta. O Sandbox é um simulador: não movimenta dinheiro, não persiste os recursos criados e seu `pix_code` não pode ser pago.

## Operação utilizada

O MiniPay chama `POST /pix` com `amount`, `currency`, `reference`, `method` e `description`. A referência é o `Guid` interno do pagamento sem separadores. A resposta é normalizada a partir de `id`, `status` e `pix_code`.

| Juntos Se Faz | MiniPay |
|---|---|
| `pending` | Pendente |
| `approved` | Pago |
| `declined` | Falhou |
| `failed` | Falhou |
| desconhecido | Pendente |

Estados desconhecidos nunca são tratados como pagos.

## Cenários de teste

O campo opcional `Pagamentos:JuntosSeFaz:SituacaoSimulada` aceita `pending`, `approved`, `declined` ou `failed`. Em branco, a API cria o cenário padrão `pending`. Esse campo existe apenas porque o contrato oficial do Sandbox permite escolher o resultado simulado.

## Limitações do Sandbox

- `GET /pix/{id}` devolve uma resposta demonstrativa e não consulta uma criação anterior.
- A documentação informa que as operações simuladas não são persistidas.
- Não há confirmação de pagamento real nem webhook necessário para este simulador.
- O controller legado da Pagsmile permanece isolado no código, mas não participa do fluxo ativo.

Uma criação real no Sandbox ainda depende do token do candidato. O token deve ficar em User Secrets e nunca ser enviado ao repositório.
