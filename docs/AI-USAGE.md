# Uso de inteligência artificial

## Objetivo deste registro

Este documento descreve como o Codex foi utilizado durante o desenvolvimento do MiniPay e diferencia as sugestões da ferramenta das decisões tomadas pelo candidato. O texto abaixo registra o raciocínio que o candidato manifestou durante a construção do projeto; não representa uma alegação de que todo o código foi escrito manualmente.

## Linha de raciocínio e decisões do candidato

### 1. Separação da solução em projetos

**Decisão do candidato:** estruturar a aplicação em projetos separados para apresentação, regras da aplicação, domínio e acesso ao banco de dados.

**Raciocínio manifestado:** como o candidato já havia desenvolvido muitas aplicações MVC, não queria concentrar controllers, regras e persistência em um único projeto. A intenção foi demonstrar conhecimento de separação de responsabilidades sem criar uma arquitetura excessivamente complexa para um desafio júnior.

**Resultado:** foram organizados os projetos `MiniPay.Web`, `MiniPay.Application`, `MiniPay.Domain`, `MiniPay.Infrastructure` e `MiniPay.Tests`.

### 2. Código em português e documentação das classes

**Decisão do candidato:** utilizar nomes de classes, propriedades e variáveis em português e adicionar comentários nas classes e propriedades principais.

**Raciocínio manifestado:** facilitar a leitura, o estudo e a explicação do código durante uma possível entrevista. O candidato priorizou compreender e conseguir defender as decisões do projeto.

**Resultado:** o domínio e os fluxos principais usam termos como `Cliente`, `Cobranca`, `Pagamento`, `SituacaoPagamento` e `DocumentoFiscal`, acompanhados de comentários XML onde são mais relevantes.

### 3. Limpeza do template

**Decisão do candidato:** remover arquivos padrão que não seriam usados nem necessários para executar o MiniPay.

**Raciocínio manifestado:** evitar que páginas e arquivos gerados pelo template transmitissem a impressão de código abandonado ou aumentassem desnecessariamente o projeto.

**Resultado:** foram mantidos somente os arquivos úteis para o fluxo implementado.

### 4. Identificadores com `Guid`

**Questionamento do candidato:** avaliar se `Guid` evitaria confusão ou colisão de identificadores quando comparado a chaves inteiras.

**Raciocínio manifestado:** buscar identificadores menos previsíveis e que continuassem únicos caso a aplicação crescesse ou integrasse dados de origens diferentes. Também houve a preocupação com possíveis chaves duplicadas.

**Decisão adotada:** utilizar `Guid` como identificador interno e estável. A escolha não foi baseada na ideia de que `int` normalmente gera duplicidade — bancos relacionais evitam isso com chaves primárias e identidade —, mas na conveniência de gerar IDs de forma distribuída e utilizá-los como referência interna antes da chamada ao gateway.

### 5. Moeda como tipo controlado

**Decisão do candidato:** não deixar a moeda como texto livre e, inicialmente, aceitar somente Real brasileiro.

**Raciocínio manifestado:** impedir erros de preenchimento e, ao mesmo tempo, preparar o domínio para uma expansão futura com outras moedas sem precisar reformular todo o modelo.

**Resultado:** foi criado o objeto de valor `Moeda`, restrito a `BRL` nesta versão.

### 6. Documento fiscal como objeto próprio

**Decisão do candidato:** retirar o documento fiscal de uma simples `string` genérica e criar um tipo que representasse CPF ou CNPJ. O upload de imagem foi deliberadamente deixado de fora.

**Raciocínio manifestado:** CPF e CNPJ possuem regras, formatos e significados próprios; por isso, não deveriam depender apenas de um campo de texto. Ao mesmo tempo, o candidato quis manter o desafio simples e não adicionar armazenamento de arquivos sem necessidade.

**Resultado:** foi criado `DocumentoFiscal`, com normalização, identificação do tipo, formatação e validação de CPF/CNPJ. A tela passou a solicitar explicitamente o tipo do documento e aplicar máscara visual.

### 7. Correção do cadastro de cobranças

**Problema identificado pelo candidato:** ao abrir “Nova cobrança”, a aplicação gerava a exceção `0.10 is not a valid value for Decimal`.

**Raciocínio manifestado:** a tela precisava funcionar corretamente na cultura brasileira, em que a apresentação decimal normalmente usa vírgula.

**Resultado:** a validação monetária deixou de depender da conversão cultural problemática do `RangeAttribute` e passou a validar valores decimais de maneira adequada. O fluxo foi recompilado e testado.

### 8. Melhoria da experiência de cadastro

**Problema identificado pelo candidato:** o campo “Documento” era genérico e não deixava claro se deveria receber CPF, CNPJ ou apenas o nome do tipo.

**Raciocínio manifestado:** o formulário deveria orientar o usuário e impedir ambiguidades, não depender de conhecimento prévio sobre a implementação interna.

**Resultado:** foram adicionados seletor CPF/CNPJ, campo numérico com máscara, texto de ajuda e validação cruzada. Também foi incluído botão de retorno após o cadastro bem-sucedido e atalho para criar uma cobrança para o cliente.

### 9. Escolha do gateway de pagamento

**Decisão inicial:** avaliar a Pagsmile para o pagamento Pix.

**Problema identificado pelo candidato:** não estava claro onde criar uma conta de testes na Pagsmile, o que impedia validar a integração de forma prática.

**Nova decisão do candidato:** utilizar o Juntos Se Faz porque o provedor disponibilizava cadastro e token para o ambiente Sandbox que o candidato conseguiria acessar e testar.

**Raciocínio manifestado:** uma integração simples, mas realmente executada contra um Sandbox autenticado, seria mais valiosa para o desafio do que manter uma integração teoricamente mais completa sem acesso às credenciais.

**Resultado:** o gateway ativo passou a ser o Juntos Se Faz, usando `POST /pix`, token Bearer e os cenários documentados `pending`, `approved`, `declined` e `failed`. A Pagsmile foi preservada de forma isolada, mas retirada do fluxo principal.

### 10. Validação real do Sandbox

**Ação do candidato:** criar a conta, configurar o token com User Secrets e executar o pagamento pela interface.

**Evidência observada:** o Sandbox aceitou a requisição, devolveu um identificador e o código `SIMULATED_PIX_NOT_PAYABLE...`. No cenário `approved`, o MiniPay registrou a passagem de `Pendente` para `Pago` e atualizou a cobrança.

**Raciocínio manifestado:** como o ambiente informa que o Pix é simulado, a interface deveria deixar claro que o código não pode ser pago por um aplicativo bancário, evitando uma expectativa incorreta.

### 11. Apresentação visual

**Decisão do candidato:** depois de concluir o fluxo funcional, melhorar a aparência e a apresentação das telas.

**Raciocínio manifestado:** a aplicação já funcionava, mas a interface padrão do Bootstrap ainda parecia um protótipo. Para apresentar o desafio, era importante ter identidade visual consistente e estados fáceis de compreender.

**Resultado:** foram criados cabeçalho com identidade do MiniPay, indicador de Sandbox, cartões de métricas, badges de situação, tabelas e formulários responsivos, estados vazios, páginas de detalhes reorganizadas e botão para copiar o código Pix.

### 12. Preparação para versionamento

**Decisão do candidato:** criar um `.gitignore` completo e iniciar o repositório Git somente depois de proteger arquivos locais.

**Raciocínio manifestado:** evitar versionar banco SQLite, caches das IDEs, pastas de compilação, logs, arquivos temporários e segredos antes do primeiro commit.

**Resultado:** o `.gitignore` foi ampliado e o repositório foi inicializado localmente na branch `main`. Nenhum commit ou repositório remoto foi criado automaticamente.

### 13. Validação da existência de CPF e CNPJ

**Sugestão do candidato:** além de validar os dígitos verificadores, avaliar uma consulta que confirmasse se o CPF ou CNPJ realmente existe.

**Raciocínio manifestado:** aumentar a confiabilidade do cadastro, mas somente se houvesse uma API gratuita e apropriada; na ausência dessa opção, registrar a ideia para evolução futura em vez de introduzir uma dependência insegura.

**Pesquisa realizada:** foram consultadas as opções oficiais da Receita Federal, do Governo Digital e do Serpro. A API CNPJ do Conecta é voltada a órgãos habilitados, enquanto o produto comercial possui apenas período de avaliação. A API oficial de CPF requer contratação e, em sua versão atual, também exige data de nascimento e não oferece Sandbox para consultas reais.

**Decisão adotada:** manter nesta versão apenas a validação matemática local e documentar a consulta cadastral como melhoria futura. Não foram integradas APIs comunitárias, pois elas não constituem comprovação oficial e adicionariam riscos de disponibilidade, privacidade e tratamento de dados pessoais.

## Como o Codex foi utilizado

O Codex auxiliou nas seguintes atividades:

- inspeção da solução e leitura das instruções do desafio;
- proposta e criação da estrutura dos projetos;
- implementação de entidades, objetos de valor, serviços, persistência e migrations;
- criação e ajuste de controllers, views e validações;
- pesquisa da documentação oficial dos gateways;
- implementação dos adapters de pagamento e configuração segura;
- elaboração de testes automatizados;
- investigação de erros apresentados pelo candidato durante a execução;
- reformulação visual das páginas;
- atualização do README, documentação do gateway e deste registro;
- preparação do `.gitignore` e inicialização local do Git.

As sugestões foram direcionadas e revisadas de forma incremental a partir dos testes manuais, dúvidas e decisões do candidato. O Codex não recebeu autorização para publicar o projeto, criar repositório remoto, realizar commit ou armazenar credenciais no código.

## Segurança e credenciais

- O token do Juntos Se Faz foi configurado pelo candidato usando .NET User Secrets.
- Nenhuma credencial real foi gravada no repositório, no README ou neste documento.
- O arquivo `.env.example` contém somente nomes de configurações e valores públicos de exemplo.
- Bancos SQLite locais, `.env`, `secrets.json`, `bin`, `obj` e configurações das IDEs estão protegidos pelo `.gitignore`.

## Verificações realizadas

Ao longo do desenvolvimento foram executados, conforme a etapa:

- restauração e compilação da solução;
- criação e aplicação de migrations do Entity Framework Core;
- inicialização local da aplicação MVC;
- verificações manuais dos cadastros, cobranças e pagamentos;
- chamada autenticada ao Sandbox realizada pelo candidato pela interface;
- testes unitários e de integração com SQLite em memória;
- testes do contrato HTTP do adapter Juntos Se Faz;
- compilação das Razor Views após o acabamento visual.

Na última verificação automatizada registrada, os 38 testes foram aprovados. A medição com Coverlet registrou 97,9% de cobertura de linhas em `MiniPay.Domain`, 83,6% em `MiniPay.Application` e 16,9% em `MiniPay.Infrastructure`. O percentual menor da infraestrutura inclui migrations, persistência e o adapter legado da Pagsmile, que não faz parte do fluxo ativo.

Os testes acrescentados por decisão do candidato priorizam comportamentos observáveis: normalização do cliente, documento incompatível com o tipo selecionado, criação e vencimento da cobrança, cobrança inexistente ou já paga, pagamento aprovado, duplicidade, falha determinada, timeout com resultado incerto e mapeamento seguro dos estados externos. O objetivo não foi apenas aumentar a quantidade de testes, mas proteger as regras que poderiam causar inconsistência financeira ou dificultar a demonstração do projeto.

## Responsabilidade do candidato

As decisões descritas neste documento foram tomadas a partir das necessidades identificadas pelo candidato durante o desenvolvimento. A IA atuou como ferramenta de apoio para implementação, pesquisa, diagnóstico e documentação. A revisão final do código, a explicação das escolhas em entrevista e a publicação do repositório permanecem sob responsabilidade do candidato.
