# Gestão de Veículos

Aplicação desktop para Windows, desenvolvida em **C#** com **Windows Forms** e **PostgreSQL**, para cadastro de marcas e veículos. Projeto desenvolvido como teste técnico, aplicando conceitos de Orientação a Objetos e separação em camadas.

## Funcionalidades

- **Cadastro de Marcas:** inserir, alterar, excluir e listar.
- **Cadastro de Veículos** (Carro, Moto e Caminhão): inserir, alterar, excluir e listar.
- **Log de transações no banco:** toda operação (INSERT, UPDATE e DELETE) na tabela `veiculo` é registrada automaticamente na tabela `logtransacao`, com o tipo da operação e a data e hora.
- **Log de erros da aplicação:** os erros são gravados em arquivo de texto.
- **Mensagens amigáveis:** os erros do banco são traduzidos em mensagens claras para o usuário.

## Demonstração da aplicação

### Tela principal

![Tela principal do sistema](img/pg_inicial.jpeg)

### Cadastro de Marcas

![Tela de cadastro de marcas](img/cad_marcas.jpeg)

### Cadastro de Veículos

![Tela de cadastro de veículos](img/cad_veiculos.jpeg)

## Tecnologias

- C# e .NET 8
- Windows Forms
- PostgreSQL (acesso com Npgsql)
- xUnit e Moq (testes unitários)

## Arquitetura

O projeto está separado em camadas, e cada uma só conhece a camada abaixo dela:

```
UI  →  Business  →  Data  →  Models
```

| Projeto | Responsabilidade |
|---|---|
| `GestaoVeiculos.UI` | Interface (Windows Forms). Só chama os Services. |
| `GestaoVeiculos.Business` | Services e tradução dos erros do banco em mensagens amigáveis. Registro do log de erros. |
| `GestaoVeiculos.Data` | Acesso ao PostgreSQL (repositórios com comandos parametrizados). |
| `GestaoVeiculos.Models` | Entidades: `Marca` e `Veiculo` (classe abstrata) com `Carro`, `Moto` e `Caminhao`. |
| `GestaoVeiculos.Tests` | Testes unitários. |

### Orientação a Objetos

- `Veiculo` é uma **classe abstrata** (Código, Placa, Modelo, Ano e Marca), com os membros abstratos `Tipo` e `ObterDescricao()`.
- `Carro`, `Moto` e `Caminhao` **herdam** de `Veiculo` e implementam esses membros.
- Os Services recebem os repositórios por **injeção de dependência no construtor**, o que permite testá-los com repositórios simulados.

## Regras de negócio

Conforme pedido no enunciado, **as validações são executadas no banco de dados**:

| Regra | Como é garantida no banco |
|---|---|
| Nome da marca obrigatório | `NOT NULL` e `CHECK` (não aceita texto vazio) |
| Nome da marca único | Índice único (sem diferenciar maiúsculas e minúsculas) |
| Não excluir marca vinculada a veículos | Chave estrangeira com `ON DELETE RESTRICT` |
| Placa obrigatória | `NOT NULL` e `CHECK` |
| Placa única | Índice único (sem diferenciar maiúsculas e minúsculas) |
| Placa no formato brasileiro (antigo ou Mercosul) | `CHECK` com expressão regular |
| Modelo obrigatório | `NOT NULL` e `CHECK` |
| Ano entre 1950 e o ano atual | Trigger `BEFORE INSERT OR UPDATE` |
| Veículo deve possuir marca | `NOT NULL` e chave estrangeira |
| Log de INSERT, UPDATE e DELETE | Trigger `AFTER INSERT OR UPDATE OR DELETE` gravando em `logtransacao` |

A camada de negócio não repete essas regras: ela **traduz o código de erro do PostgreSQL** (SQLSTATE) em uma mensagem amigável.

| Código | Situação | Mensagem exibida (exemplo) |
|---|---|---|
| `23505` | Valor duplicado | Já existe um veículo com esta placa. |
| `23001` / `23503` | Chave estrangeira | Não é possível excluir esta marca porque existem veículos vinculados a ela. |
| `23502` | Campo obrigatório nulo | Preencha todos os campos obrigatórios. |
| `23514` | Regra violada | O modelo é obrigatório. / Ano inválido: deve estar entre 1950 e o ano atual. |
| `22001` | Texto maior que o limite | A placa deve ter 7 caracteres. |

## Pré-requisitos

- Windows
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- PostgreSQL 11 ou superior (com o pgAdmin)
- Visual Studio com a carga de trabalho **Desenvolvimento para desktop com .NET** (recomendado). O arquivo de solução usa o formato `.slnx`, que exige uma versão recente do Visual Studio.

## Como executar

### 1. Clonar o repositório

```bash
git clone https://github.com/davicassol/gestao-veiculos.git
cd gestao-veiculos
```

### 2. Criar o banco de dados

Os scripts estão na pasta `database` e devem ser executados **nesta ordem**:

| Script | O que faz | Conectado ao banco |
|---|---|---|
| `01_criar_banco.sql` | Cria o banco `gestao_veiculos` | `postgres` |
| `02_estrutura.sql` | Cria as tabelas, regras e triggers | `gestao_veiculos` |

**Pelo pgAdmin:** abra o Query Tool no banco `postgres`, carregue o `01_criar_banco.sql` e execute (F5). Depois atualize a lista de bancos, abra o Query Tool no banco `gestao_veiculos`, carregue o `02_estrutura.sql` e execute o arquivo inteiro (F5).

**Pelo terminal (psql):**

```bash
psql -U postgres -f database/01_criar_banco.sql
psql -U postgres -d gestao_veiculos -f database/02_estrutura.sql
```

### 3. Configurar a conexão

O arquivo de configuração **não é versionado**, porque contém a senha do banco. Crie o arquivo `src/GestaoVeiculos.UI/appsettings.json` com o conteúdo abaixo, trocando `SUA_SENHA` pela senha do seu PostgreSQL (ajuste também o usuário e a porta, se forem diferentes):

```json
{
  "ConnectionStrings": {
    "GestaoVeiculos": "Host=localhost;Port=5432;Database=gestao_veiculos;Username=postgres;Password=SUA_SENHA"
  }
}
```

Se o arquivo não existir, a aplicação mostra uma mensagem explicando como criá-lo.

### 4. Executar a aplicação

**Pelo Visual Studio:** abra o arquivo `GestaoVeiculos/GestaoVeiculos.slnx`, defina `GestaoVeiculos.UI` como projeto de inicialização e aperte **F5**.

**Pelo terminal:**

```bash
dotnet run --project src/GestaoVeiculos.UI
```

Na tela principal, use o menu **Cadastros → Marcas** e **Cadastros → Veículos**.

> Cadastre ao menos uma marca antes de cadastrar veículos. A placa deve ser informada com 7 caracteres, sem hífen (ex.: `ABC1D23`).

## Como executar os testes

**Pelo Visual Studio:** menu **Teste → Gerenciador de Testes → Executar Todos os Testes**.

**Pelo terminal:**

```bash
dotnet test src/GestaoVeiculos.Tests/GestaoVeiculos.Tests.csproj
```

Os testes não precisam do banco de dados: usam repositórios simulados (Moq).

### Regras de negócio validadas nos testes

| Teste | Regra validada |
|---|---|
| `MarcaServiceTests.Excluir_MarcaVinculadaAVeiculo_DeveLancarMensagemAmigavel` | **Cadastro de Marcas:** não permitir excluir marcas vinculadas a veículos. O banco recusa a exclusão e o Service devolve uma mensagem amigável. |
| `VeiculoServiceTests.Inserir_PlacaDuplicada_DeveLancarMensagemAmigavel` | **Regras de negócio:** placa única. O banco recusa a placa repetida e o Service devolve uma mensagem amigável. |

## Tratamento de erros e logs

- **Exceções:** cada operação dos Services é protegida por `try/catch`, e os erros do banco viram uma `RegraNegocioException` com mensagem amigável.
- **Tela:** a interface mostra apenas a mensagem amigável, sem detalhes técnicos.
- **Erros inesperados:** um tratador global (`Application.ThreadException` e `AppDomain.UnhandledException`) registra o erro e evita que o programa feche sem aviso.
- **Log de erros:** gravado em arquivo diário, com o erro técnico completo e a mensagem exibida ao usuário. O arquivo fica na pasta `logs`, ao lado do executável (por exemplo, `src/GestaoVeiculos.UI/bin/Debug/net8.0-windows/logs/erros-AAAA-MM-DD.log`).

## Estrutura do repositório

```
gestao-veiculos/
├── database/
│   ├── 01_criar_banco.sql
│   └── 02_estrutura.sql
├── GestaoVeiculos/
│   └── GestaoVeiculos.slnx
├── src/
│   ├── GestaoVeiculos.Models/
│   ├── GestaoVeiculos.Data/
│   ├── GestaoVeiculos.Business/
│   └── GestaoVeiculos.UI/
├── tests/
│   └── GestaoVeiculos.Tests/
└── README.md
```