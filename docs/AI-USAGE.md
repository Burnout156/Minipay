# Uso de inteligência artificial

## Codex

- Etapa: inspeção inicial e fundação da arquitetura.
- Finalidade: separar domínio, persistência e apresentação; configurar EF Core com SQLite.
- Arquivos assistidos: projetos `MiniPay.Domain`, `MiniPay.Infrastructure`, referências do `MiniPay.Web`, configuração e migration inicial.
- Verificações automatizadas: build da solução, aplicação da migration e inspeção do banco local.
- Revisão humana: pendente de registro pelo candidato após revisar e compreender as alterações.

## Padronização em português e limpeza

- Etapa: tradução dos identificadores do domínio, persistência e MVC.
- Finalidade: facilitar a leitura e explicação do projeto pelo candidato.
- Limpeza: remoção de páginas e arquivos vazios do template padrão sem uso na aplicação.
- Verificações automatizadas: recriação da migration, build e inicialização da aplicação.

## Documentação do código

- Etapa: inclusão de comentários XML nas classes e propriedades principais.
- Finalidade: melhorar o IntelliSense e facilitar a compreensão das responsabilidades e regras técnicas.

## Fluxos funcionais e Pagsmile

- Etapas: clientes, cobranças, pagamentos, dashboard, API, webhook, testes e documentação.
- Fontes consultadas: documentação oficial da Pagsmile para ambiente, Pix e notificações.
- Arquivos assistidos: `MiniPay.Application`, serviços e adapter em `MiniPay.Infrastructure`, controllers/views em `MiniPay.Web`, `MiniPay.Tests`, README e documentação do gateway.
- Verificações: restore, build, migrations, testes automatizados e inicialização HTTP local.
- Limitação: não foram fornecidas credenciais nem uma URL pública; nenhuma transação Sandbox real foi alegada.

## Objetos de valor

- Etapa: criação de `Moeda` e `DocumentoFiscal` no domínio.
- Finalidade: restringir a moeda a BRL e validar/normalizar CPF ou CNPJ antes da persistência e integração.
- Verificações: testes unitários, build e migration do Entity Framework Core.

## Correção de validação monetária

- Etapa: substituição de `RangeAttribute` por validação decimal independente de cultura.
- Motivo: o limite `0.10` não podia ser convertido quando a aplicação utilizava a cultura `pt-BR`.
- Verificações: renderização da tela de nova cobrança em português e inglês, build e testes.

## Formulário de documento fiscal

- Etapa: inclusão da seleção CPF/CNPJ, máscara visual e validação cruzada entre tipo e número.
- Finalidade: tornar o campo compreensível e impedir que um CNPJ seja enviado como CPF, ou o inverso.
- Verificações: testes de modelo, build e renderização da tela de novo cliente.

## Navegação e acesso ao Sandbox

- Etapa: inclusão dos botões de retorno e criação de cobrança a partir do cliente.
- Pesquisa: confirmação do processo oficial de onboarding e acesso ao dashboard da Pagsmile.

## Integração Juntos Se Faz

- Etapa: substituição do gateway ativo pelo Sandbox Juntos Se Faz.
- Fontes consultadas: cadastro e referência oficial da API v1 do provedor.
- Arquivos assistidos: opções e adapter HTTP, injeção de dependência, serviço de pagamentos, tela de detalhes, configuração, testes, README e `docs/GATEWAY.md`.
- Decisões: uso de `POST /pix` com token Bearer; estados simulados explícitos; aviso de código Pix não pagável; Pagsmile preservada, porém fora do fluxo ativo.
- Verificações automatizadas: build e suíte de testes da solução.
- Limitação: sem token do candidato, não foi realizada nem alegada uma chamada autenticada ao Sandbox.

## Acabamento visual

- Etapa: reformulação visual responsiva das telas MVC.
- Finalidade: apresentar o desafio com identidade fintech consistente, melhor hierarquia, acessibilidade e leitura dos estados.
- Arquivos assistidos: layout compartilhado, folha de estilos, dashboard, listagens, formulários e páginas de detalhes.
- Decisões: Bootstrap preservado, sem dependências externas; navegação responsiva, badges de situação, estados vazios e ação de copiar o Pix.
- Verificações automatizadas: compilação Razor e suíte de testes da solução.
