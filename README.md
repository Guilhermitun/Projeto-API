<<<<<<< HEAD
# Chapter API

API REST do aplicativo **Chapter**, para cadastro, consulta, atualização e exclusão de livros. Projeto desenvolvido para a disciplina **Desenvolvimento de APIs** (arquitetura em camadas, SQL Server, JWT e Swagger).

## Tecnologias

- ASP.NET Core Web API (.NET 10)
- Entity Framework Core + SQL Server
- Autenticação e autorização JWT
- Swagger (Swashbuckle)
- Tratamento global de exceções

## Arquitetura

```
Controllers   → recebe a requisição HTTP e devolve o status adequado
Repositories  → regras de persistência e consulta
Contexts      → mapeamento das tabelas com o Entity Framework
Models        → entidades Livro e Usuario
ViewModels    → contratos de entrada (login e livro)
Middlewares   → captura de exceções e respostas de erro em JSON
```

## Banco de dados

1. Instale o **SQL Server** e o **SSMS** (ou Azure Data Studio).
2. Execute o script `Scripts/db.sql`.
3. Confira a connection string em `Chapter.WebApi/appsettings.json` se o servidor não for `localhost`.

Usuários de teste criados pelo script:

| E-mail            | Senha | Tipo            | Pode excluir livros |
|-------------------|-------|-----------------|---------------------|
| email@email.br    | 4321  | 1 (admin)       | Sim                 |
| teste@teste.br    | 6789  | 0 (comum)       | Não                 |

## Como executar

```bash
cd Chapter.WebApi
dotnet restore
dotnet run --launch-profile http
```

- Swagger: `http://localhost:5000`
- Base da API: `http://localhost:5000/api`

## Endpoints

| Método | Rota              | Autenticação        | Status de sucesso |
|--------|-------------------|---------------------|-------------------|
| GET    | `/api/Livros`     | Pública             | 200               |
| GET    | `/api/Livros/{id}`| Pública             | 200 / 404         |
| POST   | `/api/Livros`     | JWT (qualquer tipo) | 201 / 400 / 401   |
| PUT    | `/api/Livros/{id}`| JWT (qualquer tipo) | 204 / 400 / 401 / 404 |
| DELETE | `/api/Livros/{id}`| JWT **admin (tipo 1)** | 204 / 401 / 403 / 404 |
| POST   | `/api/Login`      | Pública             | 200 / 401         |

### Login (Insomnia / Postman / Swagger)

```http
POST /api/Login
Content-Type: application/json

{
  "email": "email@email.br",
  "senha": "4321"
}
```

Use o token retornado no cabeçalho:

```http
Authorization: Bearer {token}
```

No Swagger, clique em **Authorize**, cole o token e teste POST, PUT e DELETE.

### Cadastro de livro

```json
{
  "titulo": "Dom Casmurro",
  "quantidadePaginas": 256,
  "disponivel": true
}
```

## Segurança

- Operações de escrita exigem token JWT válido.
- Exclusão é restrita ao perfil administrador (`Tipo = 1`).
- Senhas novas podem ser armazenadas com **BCrypt**; o login também aceita o formato em texto do `db.sql` do material didático.
- Consultas usam Entity Framework (comandos parametrizados), reduzindo risco de SQL Injection.
- Exceções de negócio, recurso não encontrado e erros internos devolvem JSON com o código HTTP correspondente (400, 401, 404, 500).

## Testes manuais sugeridos

1. `GET /api/Livros` sem token → 200.
2. `POST /api/Livros` sem token → 401.
3. `POST /api/Login` com senha errada → 401.
4. Login como comum, `DELETE /api/Livros/1` → 403.
5. Login como admin, `DELETE /api/Livros/1` → 204.
6. `GET /api/Livros/999` → 404.
=======
# Chapter API

API REST do aplicativo **Chapter**, para cadastro, consulta, atualização e exclusão de livros. Projeto desenvolvido para a disciplina **Desenvolvimento de APIs** (arquitetura em camadas, SQL Server, JWT e Swagger).

## Tecnologias

- ASP.NET Core Web API (.NET 10)
- Entity Framework Core + SQL Server
- Autenticação e autorização JWT
- Swagger (Swashbuckle)
- Tratamento global de exceções

## Arquitetura

```
Controllers   → recebe a requisição HTTP e devolve o status adequado
Repositories  → regras de persistência e consulta
Contexts      → mapeamento das tabelas com o Entity Framework
Models        → entidades Livro e Usuario
ViewModels    → contratos de entrada (login e livro)
Middlewares   → captura de exceções e respostas de erro em JSON
```

## Banco de dados

1. Instale o **SQL Server** e o **SSMS** (ou Azure Data Studio).
2. Execute o script `Scripts/db.sql`.
3. Confira a connection string em `Chapter.WebApi/appsettings.json` se o servidor não for `localhost`.

Usuários de teste criados pelo script:

| E-mail            | Senha | Tipo            | Pode excluir livros |
|-------------------|-------|-----------------|---------------------|
| email@email.br    | 4321  | 1 (admin)       | Sim                 |
| teste@teste.br    | 6789  | 0 (comum)       | Não                 |

## Como executar

```bash
cd Chapter.WebApi
dotnet restore
dotnet run --launch-profile http
```

- Swagger: `http://localhost:5000`
- Base da API: `http://localhost:5000/api`

## Endpoints

| Método | Rota              | Autenticação        | Status de sucesso |
|--------|-------------------|---------------------|-------------------|
| GET    | `/api/Livros`     | Pública             | 200               |
| GET    | `/api/Livros/{id}`| Pública             | 200 / 404         |
| POST   | `/api/Livros`     | JWT (qualquer tipo) | 201 / 400 / 401   |
| PUT    | `/api/Livros/{id}`| JWT (qualquer tipo) | 204 / 400 / 401 / 404 |
| DELETE | `/api/Livros/{id}`| JWT **admin (tipo 1)** | 204 / 401 / 403 / 404 |
| POST   | `/api/Login`      | Pública             | 200 / 401         |

### Login (Insomnia / Postman / Swagger)

```http
POST /api/Login
Content-Type: application/json

{
  "email": "email@email.br",
  "senha": "4321"
}
```

Use o token retornado no cabeçalho:

```http
Authorization: Bearer {token}
```

No Swagger, clique em **Authorize**, cole o token e teste POST, PUT e DELETE.

### Cadastro de livro

```json
{
  "titulo": "Dom Casmurro",
  "quantidadePaginas": 256,
  "disponivel": true
}
```

## Segurança

- Operações de escrita exigem token JWT válido.
- Exclusão é restrita ao perfil administrador (`Tipo = 1`).
- Senhas novas podem ser armazenadas com **BCrypt**; o login também aceita o formato em texto do `db.sql` do material didático.
- Consultas usam Entity Framework (comandos parametrizados), reduzindo risco de SQL Injection.
- Exceções de negócio, recurso não encontrado e erros internos devolvem JSON com o código HTTP correspondente (400, 401, 404, 500).

## Testes manuais sugeridos

1. `GET /api/Livros` sem token → 200.
2. `POST /api/Livros` sem token → 401.
3. `POST /api/Login` com senha errada → 401.
4. Login como comum, `DELETE /api/Livros/1` → 403.
5. Login como admin, `DELETE /api/Livros/1` → 204.
6. `GET /api/Livros/999` → 404.
>>>>>>> bd62d182f18b884fe8a776a613f691d08f288e11
