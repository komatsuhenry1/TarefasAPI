# TarefasAPI — Estrutura DDD & Introdução à Autenticação

> Documento de referência do projeto. Recapitula a arquitetura em camadas (DDD)
> que aplicamos e introduz, passo a passo, como adicionar autenticação JWT.

---

## Parte 1 — A estrutura DDD que aplicamos

O projeto está dividido em **4 projetos (camadas)**, cada um com uma
responsabilidade única. A regra de ouro do DDD aqui é o **sentido das
dependências**: as camadas de fora dependem das de dentro, **nunca o contrário**.

```
┌─────────────────────────────────────────────────────────┐
│  TarefasAPI            (Apresentação / API)               │  ← projeto de STARTUP
│  Controllers, Program.cs, appsettings.json                │
│      │ depende de ▼                                       │
│  TarefasAPI.Application (Aplicação / Casos de uso)        │
│  Services, Interfaces de Service, DTOs                    │
│      │ depende de ▼                                       │
│  TarefasAPI.Domain      (Domínio / Regras de negócio)     │  ← NÚCLEO, não depende de ninguém
│  Entities, Interfaces de Repository                       │
│      ▲ implementado por                                   │
│  TarefasAPI.Infraestructure (Infraestrutura / Detalhes)   │
│  DbContext, Repositories, Migrations                      │
└─────────────────────────────────────────────────────────┘
```

### 1.1 — Domain (o coração)
Projeto: **`TarefasAPI.Domain`**

É o núcleo do sistema. **Não depende de nenhuma outra camada** e não conhece banco
de dados, HTTP nem framework. Aqui ficam:

- **Entities** — as regras de negócio vivem dentro da própria entidade.
  Ex.: [`Tarefa`](../TarefasAPI.Domain/Entities/Tarefa.cs) tem:
  - **setters privados** (`get; private set;`) → ninguém altera o estado por fora;
  - um **construtor que valida** (título não vazio, máx. 200 chars, etc.);
  - **métodos de comportamento** (`Concluir`, `AtualizarTitulo`) em vez de deixar
    qualquer um mexer nos campos. Isso se chama *encapsulamento* / *entidade rica*.
- **Repositories (interfaces)** — apenas o **contrato** do que o domínio precisa,
  ex.: [`ITarefaRepository`](../TarefasAPI.Domain/Repositories/ITarefaRepository.cs)
  e [`IUserRepository`](../TarefasAPI.Domain/Repositories/IUserRepository.cs).
  O domínio diz *"preciso saber buscar um usuário por email"* sem saber **como**
  (se é SQL Server, Mongo, memória...).

### 1.2 — Application (os casos de uso)
Projeto: **`TarefasAPI.Application`**

Orquestra o fluxo de cada operação. Depende **só do Domain**. Aqui ficam:

- **Services** — a lógica de aplicação. Ex.:
  [`TarefaService`](../TarefasAPI.Application/Services/TarefaService.cs) recebe um
  DTO, cria/busca a entidade, chama o repositório e devolve um DTO de resposta.
  Repare que ele depende da **interface** `ITarefaRepository`, não da implementação.
- **Interfaces de Service** — contratos como
  [`ITarefaService`](../TarefasAPI.Application/Services/Interfaces/ITarefaService.cs).
- **DTOs (Data Transfer Objects)** — objetos de entrada/saída da API
  (ex.: `CriarTarefaRequestDTO`, `TarefaResponseDTO`). Servem para **não expor a
  entidade do domínio diretamente** na borda da aplicação. A conversão é feita por
  métodos como `TarefaResponseDTO.FromEntity(...)`.

### 1.3 — Infraestructure (os detalhes técnicos)
Projeto: **`TarefasAPI.Infraestructure`**

Implementa "o como". Depende do Domain (para implementar as interfaces dele). Aqui ficam:

- **DbContext** — [`AppDbContext`](../TarefasAPI.Infraestructure/Data/AppDbContext.cs),
  a ponte com o Entity Framework / SQL Server. Cada `DbSet<T>` é uma tabela.
- **Repositories (implementações)** — ex.:
  [`TarefaRepository`](../TarefasAPI.Infraestructure/Repositories/TarefaRepository.cs)
  e [`UserRepository`](../TarefasAPI.Infraestructure/Repositories/UserRepository.cs).
  São quem de fato fala com o banco, cumprindo o contrato definido no Domain.
- **Migrations** — o histórico versionado do schema do banco.

### 1.4 — API / Apresentação (a borda)
Projeto: **`TarefasAPI`** (o **startup project**)

A porta de entrada HTTP. Aqui ficam:

- **Controllers** — ex.:
  [`TarefasController`](../TarefasAPI/Controllers/TarefasController.cs) e
  [`AuthenticationController`](../TarefasAPI/Controllers/AuthenticationController.cs).
  Recebem a requisição, chamam a Service e devolvem o HTTP status correto.
- **`Program.cs`** — a *composição* de tudo: registra no contêiner de injeção de
  dependência (DI) qual implementação responde a cada interface.

### 1.5 — A "cola": Injeção de Dependência
É no [`Program.cs`](../TarefasAPI/Program.cs) que tudo se conecta. Cada linha
`AddScoped` diz *"quando alguém pedir esta interface, entregue esta implementação"*:

```csharp
builder.Services.AddScoped<ITarefaRepository, TarefaRepository>();
builder.Services.AddScoped<ITarefaService, TarefaService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
```

Por isso o `TarefaService` pode pedir `ITarefaRepository` no construtor sem saber
qual classe concreta vai chegar — quem decide é o `Program.cs`. **É isso que
mantém as camadas desacopladas.**

### 1.6 — Fluxo completo de uma requisição
```
Requisição HTTP
   ▼
Controller (API)            → recebe o DTO de request
   ▼
Service (Application)       → orquestra o caso de uso
   ▼
Entity (Domain)            → aplica as regras de negócio
   ▼
Repository (Infra)         → persiste/consulta no banco via DbContext
   ▼
DTO de response (Application) ← volta pela mesma trilha até o Controller
```

---

## Parte 2 — Introdução à Autenticação (JWT)

### 2.1 — A intuição
**JWT (JSON Web Token)** é um "crachá" assinado digitalmente que o servidor entrega
no login. Fluxo:

```
1. LOGIN     → cliente manda email + senha; a API confere
2. EMISSÃO   → API gera um token assinado e devolve
3. USO       → cliente reenvia o token em TODA request:
               Authorization: Bearer eyJhbGci...
4. VALIDAÇÃO → API valida a ASSINATURA do token (sem ir ao banco) e
               libera/bloqueia endpoints marcados com [Authorize]
```

Ponto-chave: o token é **auto-suficiente**. A API confia nele porque foi assinado
com uma **chave secreta** que só o servidor conhece. Alterar 1 byte quebra a assinatura.

Estrutura de um JWT (`header.payload.signature`):
- **Header** — o algoritmo (ex.: HS256).
- **Payload (claims)** — dados **não sensíveis**: `userId`, `email`, expiração.
  ⚠️ É só Base64, **qualquer um lê** — nunca coloque senha aqui.
- **Signature** — o que garante a autenticidade.

### 2.2 — O que JÁ existe no projeto
O scaffolding de autenticação já foi criado, mas ainda está **incompleto**:

| Peça | Arquivo | Estado |
|------|---------|--------|
| Entidade | [`User`](../TarefasAPI.Domain/Entities/User.cs) | ⚠️ Sem construtor/validação; campo `Password` guarda texto puro |
| Interface repo | [`IUserRepository`](../TarefasAPI.Domain/Repositories/IUserRepository.cs) | ✅ Definida |
| Repo | [`UserRepository`](../TarefasAPI.Infraestructure/Repositories/UserRepository.cs) | ⚠️ `SaveChangesAsync()` lança `NotImplementedException` |
| Service | [`AuthenticationService`](../TarefasAPI.Application/Services/AuthenticationService.cs) | ⚠️ `Cadastrar` e `Login` lançam `NotImplementedException` |
| Controller | [`AuthenticationController`](../TarefasAPI/Controllers/AuthenticationController.cs) | ⚠️ Não dá `await` no resultado da service |
| Program.cs | [`Program.cs`](../TarefasAPI/Program.cs) | ⚠️ Tem `UseAuthorization` mas falta `AddAuthentication`/`UseAuthentication` |

### 2.3 — Passo a passo para completar

#### Passo 1 — Instalar pacotes
```powershell
# JWT no projeto de startup
dotnet add TarefasAPI package Microsoft.AspNetCore.Authentication.JwtBearer

# Hash de senha (BCrypt) na camada Application
dotnet add TarefasAPI.Application package BCrypt.Net-Next
```

#### Passo 2 — Endurecer a entidade `User`
Seguir o padrão da `Tarefa`: setters privados, **construtor que valida** email/nome
e, principalmente, **guardar o hash da senha — nunca o texto puro**. Renomeie a ideia
de `Password` para algo como `PasswordHash` para deixar a intenção explícita.

#### Passo 3 — Email único no banco
No `OnModelCreating` do [`AppDbContext`](../TarefasAPI.Infraestructure/Data/AppDbContext.cs),
criar índice único no `Email` para impedir cadastro duplicado:

```csharp
modelBuilder.Entity<User>()
    .HasIndex(u => u.Email)
    .IsUnique();
```

#### Passo 4 — Migration
Lembre dos parâmetros `--project` / `--startup-project` (o DbContext fica na Infra,
o startup é o TarefasAPI) **e garanta que o build passa antes**:

```powershell
dotnet ef migrations add AddUserConstraints --project TarefasAPI.Infraestructure --startup-project TarefasAPI
dotnet ef database update            --project TarefasAPI.Infraestructure --startup-project TarefasAPI
```

#### Passo 5 — Corrigir o `UserRepository`
Implementar de verdade o `SaveChangesAsync()` (hoje lança exceção):
```csharp
public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
```

#### Passo 6 — Serviço gerador de token
Criar um `ITokenService` / `TokenService` na camada **Application** com um método
`GerarToken(User user)` que monta os *claims* (id, email), define a expiração e
**assina com a chave secreta** do `appsettings`.

#### Passo 7 — Implementar o `AuthenticationService`
- **Cadastrar**: verifica se o email já existe → `BCrypt.HashPassword(senha)` →
  cria o `User` → `Criar(user)` + `SaveChangesAsync()`.
- **Login**: busca por email → `BCrypt.Verify(senhaDigitada, user.PasswordHash)` →
  se bater, chama o `TokenService` e **devolve o token**; senão, erro de credenciais.

#### Passo 8 — Ajustar o `AuthenticationController`
Dar `await` nas chamadas (hoje faltam) e devolver os status corretos. Os dois
endpoints (`Cadastrar` e `Login`) devem ser **públicos**.
> ⚠️ Atenção: as duas actions hoje usam `[HttpPost]` na **mesma rota** — o ASP.NET
> não consegue distinguir. Diferencie com `[HttpPost("cadastrar")]` e `[HttpPost("login")]`.

#### Passo 9 — Configurar o `Program.cs`
**a)** Em `appsettings.json`:
```json
"Jwt": {
  "Key": "uma-chave-secreta-bem-longa-minimo-32-caracteres",
  "Issuer": "TarefasAPI",
  "Audience": "TarefasAPI"
}
```
**b)** Registrar os serviços (antes do `builder.Build()`): `AddAuthentication(...)`
seguido de `AddJwtBearer(...)` configurando validação de assinatura, issuer,
audience e expiração. Registrar também o `ITokenService` no DI.

**c)** No pipeline, adicionar `app.UseAuthentication();` **logo ANTES** de
`app.UseAuthorization();` — autenticação (*quem é você?*) sempre vem antes de
autorização (*você pode?*).

#### Passo 10 — Proteger endpoints
`[Authorize]` nas controllers/métodos que exigem login (ex.: `TarefasController`);
`[AllowAnonymous]` nos de auth. No Swagger, dá para adicionar o botão **Authorize**
para testar enviando o token.

### 2.4 — Fluxo final esperado
```
POST /api/v1/authentication/cadastrar → cria User (senha vira hash BCrypt)
POST /api/v1/authentication/login     → confere hash → gera JWT → devolve token
GET  /api/v1/tarefas   → [Authorize]  → só passa com:
                          Authorization: Bearer <token>
```
