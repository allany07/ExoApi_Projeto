# ExoApi — Gerenciamento de Projeto

API REST desenvolvida em ASP.NET Core 8, C# e SQL Server. Implementa operações CRUD de projetos, autenticação JWT, autorização por perfil, tratamento de erros e documentação Swagger.

## 1. Requisitos

- .NET 8 SDK
- SQL Server (Express ou Developer)
- SQL Server Management Studio (SSMS) ou Azure Data Studio
- Visual Studio 2022 ou Visual Studio Code
- Insomnia, Postman ou a extensão REST Client do VS Code

> Observação: a atividade menciona Visual Studio 2019, mas o link do PDF aponta para Visual Studio Code. Este projeto utiliza .NET 8, que requer Visual Studio 2022 (ou VS Code com .NET 8 SDK). Não é compatível com Visual Studio 2019.

## 2. Banco de dados

1. Abra o SSMS e conecte-se ao SQL Server.
2. Abra `database/ExoApiDb.sql`.
3. Execute o script.
4. Confira se foram criadas as tabelas `Usuarios` e `Projetos`.

O arquivo `db.sql` original fornecido na atividade continha `Livros` e `Usuarios`, mas não continha `Projetos`. Por isso, foi criado um script próprio para a ExoApi, preservando a tabela de usuários e acrescentando a tabela de projetos.

## 3. Configurar conexão

Edite `appsettings.json` e ajuste `ConnectionStrings:DefaultConnection` para o seu servidor.

Exemplos:
- SQL Server local: `Server=localhost;Database=ExoApiDb;Trusted_Connection=True;TrustServerCertificate=True`
- SQL Server Express: `Server=localhost\\SQLEXPRESS;Database=ExoApiDb;Trusted_Connection=True;TrustServerCertificate=True`

Troque também `Jwt:Key` por uma chave secreta longa e exclusiva. Em produção, use variável de ambiente ou Secret Manager; não publique segredos reais no GitHub.

## 4. Executar

No terminal, dentro da pasta do projeto:

```bash
dotnet restore
dotnet run
```

A aplicação cria as tabelas caso ainda não existam e insere dados demonstrativos se as tabelas estiverem vazias.

Em ambiente Development, o Swagger estará disponível no endereço mostrado no terminal, normalmente `/swagger`.

## 5. Usuário inicial para testes

- E-mail: `admin@exoapi.com`
- Senha: `Admin@123`
- Perfil: `Admin`

Esse usuário é criado automaticamente apenas quando a tabela Usuarios está vazia. Altere a senha após o primeiro teste e não utilize essas credenciais em produção.

## 6. Endpoints

| Método | Rota | Acesso | Descrição |
|---|---|---|---|
| POST | `/api/auth/login` | Público | Autentica e retorna JWT |
| GET | `/api/projetos` | Público | Lista projetos |
| GET | `/api/projetos/{id}` | Público | Consulta projeto |
| POST | `/api/projetos` | Autenticado | Cadastra projeto |
| PUT | `/api/projetos/{id}` | Autenticado | Atualiza projeto |
| DELETE | `/api/projetos/{id}` | Admin | Exclui projeto |

### Exemplo de login

`POST /api/auth/login`

```json
{
  "email": "admin@exoapi.com",
  "senha": "Admin@123"
}
```

Copie o campo `token` da resposta e envie nas operações protegidas:

`Authorization: Bearer SEU_TOKEN`

### Exemplo de cadastro

`POST /api/projetos`

```json
{
  "nome": "Desenvolvimento do portal",
  "descricao": "Criacao de um portal institucional",
  "status": "Planejado",
  "dataInicio": "2026-12-10",
  "dataFim": "2027-02-10"
}
```

Status aceitos: `Planejado`, `Em andamento`, `Concluído` e `Cancelado`.

## 7. Códigos HTTP

- `200 OK`: consulta ou atualização realizada.
- `201 Created`: projeto cadastrado.
- `204 No Content`: projeto excluído.
- `400 Bad Request`: dados inválidos.
- `401 Unauthorized`: token ausente ou inválido.
- `403 Forbidden`: usuário autenticado sem permissão de Admin.
- `404 Not Found`: projeto não encontrado.
- `500 Internal Server Error`: erro interno não tratado; a resposta é padronizada pelo middleware global.

## 8. Organização do projeto

```text
ExoApi/
├── Controllers/
│   ├── AuthController.cs
│   └── ProjetosController.cs
├── Data/
│   ├── DatabaseSeeder.cs
│   └── ExoApiContext.cs
├── DTOs/
│   ├── AuthDtos.cs
│   └── ProjetoDtos.cs
├── Models/
│   ├── Projeto.cs
│   └── Usuario.cs
├── Services/
│   ├── IProjetoService.cs
│   ├── ProjetoService.cs
│   ├── ITokenService.cs
│   └── TokenService.cs
├── database/
│   └── ExoApiDb.sql
├── appsettings.json
├── ExoApi.csproj
├── ExoApi.http
└── Program.cs
```

## 9. Testes recomendados

1. GET `/api/projetos`: deve retornar a lista.
2. GET `/api/projetos/9999`: deve retornar 404.
3. POST `/api/auth/login` com credenciais corretas: deve retornar token.
4. POST `/api/projetos` sem token: deve retornar 401.
5. POST `/api/projetos` com token válido: deve retornar 201.
6. PUT `/api/projetos/{id}` com token: deve retornar 200.
7. DELETE `/api/projetos/{id}` com token Admin: deve retornar 204.
8. DELETE com token de perfil Usuario: deve retornar 403.

## 10. Publicar no GitHub

1. Crie um repositório público chamado `ExoApi`.
2. Não publique senhas, tokens ou chaves reais.
3. Envie a pasta do projeto (sem `bin/` e `obj/`).
4. Confira se `README.md`, código e script SQL estão no repositório.
5. Copie o link público e envie no AVA.

## Observações técnicas

- A senha é armazenada usando hash BCrypt.
- O token JWT possui validade configurável.
- O endpoint DELETE exige perfil `Admin`.
- A API utiliza DTOs e validação de entrada.
- O projeto utiliza `EnsureCreated` para facilitar a primeira execução em ambiente de atividade. Para evolução de um sistema real, prefira migrations do Entity Framework Core.
