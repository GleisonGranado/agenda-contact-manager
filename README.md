# Agenda de Contatos

Aplicação web para gerenciamento de contatos, desenvolvida como projeto de avaliação técnica. Permite cadastrar, consultar, editar, excluir e pesquisar contatos, com validação de dados e persistência em banco SQLite.

## Funcionalidades

- Cadastro de contatos com nome, e-mail e telefone.
- Listagem de contatos.
- Edição e exclusão de contatos.
- Busca por nome ou e-mail.
- Validação dos campos.
- Verificação de e-mails duplicados.
- Feedback visual para operações realizadas.
- Interface responsiva.
- Alternância entre tema claro e escuro.

## Tecnologias utilizadas

### Backend
- C# / .NET 11
- ASP.NET Core Web API
- Entity Framework Core 11
- SQLite
- FluentValidation
- Swagger / OpenAPI
- xUnit

### Frontend
- Vue 3
- TypeScript
- Vite
- Axios
- Vitest
- Vue Test Utils

## Estrutura do projeto

```text
agenda-contact-manager/
├── backend/
│   ├── Agenda.Core/
│   ├── Agenda.Infrastructure/
│   ├── Agenda.API/
│   ├── Agenda.Tests/
│   └── Agenda.slnx
├── frontend/
│   ├── src/
│   ├── package.json
│   └── vite.config.ts
├── .gitignore
└── README.md
```

### Organização do backend

- **Agenda.Core:** entidades, interfaces, serviços e regras de negócio.
- **Agenda.Infrastructure:** acesso a dados, Entity Framework Core e repositórios.
- **Agenda.API:** controllers, configurações e endpoints HTTP.
- **Agenda.Tests:** testes automatizados do backend.

## Pré-requisitos

Antes de executar o projeto, tenha instalado:

- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- [Node.js](https://nodejs.org/) — versão 22.18 ou superior, conforme os requisitos do projeto.
- npm (instalado junto com o Node.js).

## Como executar

O backend e o frontend devem ser executados em terminais separados.

### 1. Backend

Abra um terminal na pasta raiz do projeto e execute:

```bash
cd backend
```

Restaure as dependências:

```bash
dotnet restore
```

Aplique as migrations para criar ou atualizar o banco de dados SQLite:

```bash
dotnet ef database update --project Agenda.Infrastructure --startup-project Agenda.API
```

Inicie a API:

```bash
dotnet run --project Agenda.API
```

A API estará disponível em:

- API: http://localhost:5254
- Swagger: http://localhost:5254/swagger

O Swagger fica disponível quando a aplicação é executada no ambiente Development.

> Caso o comando `dotnet ef` não esteja disponível, instale a ferramenta com:
>
> ```bash
> dotnet tool install --global dotnet-ef --version 11.0.0
> ```

### 2. Frontend

Abra outro terminal na pasta raiz do projeto:

```bash
cd frontend
```

Instale as dependências:

```bash
npm install
```

Inicie a aplicação:

```bash
npm run dev
```

A aplicação estará disponível em:

http://localhost:5173

O frontend utiliza a API em `http://localhost:5254/api`.

## Endpoints da API

| Método | Endpoint | Descrição |
|---|---|---|
| GET | `/api/Contacts` | Lista todos os contatos |
| GET | `/api/Contacts/{id}` | Busca um contato pelo ID |
| POST | `/api/Contacts` | Cadastra um novo contato |
| PUT | `/api/Contacts/{id}` | Atualiza um contato |
| DELETE | `/api/Contacts/{id}` | Exclui um contato |

### Validações e respostas

- Campos obrigatórios e formatos são validados antes do processamento.
- E-mails duplicados não são permitidos.
- A API retorna códigos HTTP apropriados, como `400`, `404` e `409`, conforme o resultado da operação.

## Testes

### Backend

Na pasta `backend`, execute:

```bash
dotnet test Agenda.slnx
```

### Frontend

Na pasta `frontend`, execute:

```bash
npm test -- --run
```

### Build do frontend

Para verificar a tipagem e gerar a versão de produção:

```bash
npm run build
```

## Banco de dados

O projeto utiliza SQLite com Entity Framework Core Code First. As migrations definem a estrutura do banco de dados e podem ser aplicadas com o comando apresentado na seção de execução do backend.