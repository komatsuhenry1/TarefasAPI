# Implementação da Autenticação — Passo a Passo

> Guia direto, com código pronto pra colar, baseado no estado atual do projeto.
> **Ainda não subimos a migration da tabela `Users`** — ela é criada no Passo 3.

---

## A ordem certa (e por que a sua estava invertida)

Você perguntou: *migration → controller → application → domain → infra?*

No DDD a gente **constrói de dentro pra fora**, porque o `Domain` é o núcleo e não
depende de ninguém. E a **migration não vem primeiro**: ela é o "espelho" da entidade,
então só faz sentido criá-la **depois** que a entidade + o `DbContext` estão prontos.

```
1. Domain        → ajustar a entidade User (construtor + hash)
2. DbContext     → índice único no Email
3. Migration     → criar e aplicar a tabela Users          ◄── aqui!
4. Infra         → corrigir o UserRepository
5. Application   → TokenService + AuthenticationService + DTOs
6. API           → Controller + Program.cs (config JWT)
```

## O que você já tem
- ✅ Entidade [`User`](../TarefasAPI.Domain/Entities/User.cs) (mas sem construtor → hoje é **impossível criar** um User)
- ✅ `DbSet<User>` no [`AppDbContext`](../TarefasAPI.Infraestructure/Data/AppDbContext.cs)
- ✅ [`IUserRepository`](../TarefasAPI.Domain/Repositories/IUserRepository.cs) + [`UserRepository`](../TarefasAPI.Infraestructure/Repositories/UserRepository.cs) (mas `SaveChangesAsync` lança exceção)
- ✅ [`AuthenticationService`](../TarefasAPI.Application/Services/AuthenticationService.cs) e [`AuthenticationController`](../TarefasAPI/Controllers/AuthenticationController.cs) (mas só com `NotImplementedException`)
- ✅ Pacote `System.IdentityModel.Tokens.Jwt` já no `Application.csproj`
- ❌ Falta: gerar o token, hash de senha, e configurar o JWT no `Program.cs`

---

## Passo 0 — Instalar pacotes que faltam
```powershell
# hash de senha + leitura de config (IConfiguration) na camada Application
dotnet add TarefasAPI.Application package BCrypt.Net-Next
dotnet add TarefasAPI.Application package Microsoft.Extensions.Configuration.Abstractions

# validação do token JWT no projeto de API (startup)
dotnet add TarefasAPI package Microsoft.AspNetCore.Authentication.JwtBearer
```

---

## Passo 1 — Domain: dar um construtor à entidade `User`
Hoje os setters são privados e **não há construtor** → ninguém consegue criar um `User`.
Trocamos `Password` por `PasswordHash` (deixa explícito que guardamos o **hash**, nunca a senha pura).

**`TarefasAPI.Domain/Entities/User.cs`**
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TarefasAPI.Domain.Entities
{
    [Table("Users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; private set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; private set; }

        [Required]
        [MaxLength(200)]
        public string Email { get; private set; }

        [Required]
        public string PasswordHash { get; private set; }

        [Column("criado_em")]
        public DateTime CriadoEm { get; private set; }

        [Column("atualizado_em")]
        public DateTime? AtualizadoEm { get; private set; }

        // construtor vazio exigido pelo EF Core
        private User() { }

        public User(string name, string email, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("O nome não pode ser vazio.");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("O email não pode ser vazio.");

            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            PasswordHash = passwordHash;
            CriadoEm = DateTime.UtcNow;
        }
    }
}
```

---

## Passo 2 — DbContext: e-mail único
Impede dois usuários com o mesmo e-mail.

**`TarefasAPI.Infraestructure/Data/AppDbContext.cs`** — dentro do `OnModelCreating`:
```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<User>()
        .HasIndex(u => u.Email)
        .IsUnique();
}
```

---

## Passo 3 — Migration (criar a tabela `Users`)
Agora sim. Lembre dos parâmetros (`DbContext` está na Infra, startup é o TarefasAPI)
e **garanta que o build passa antes** (foi o que falhou no começo):

```powershell
dotnet ef migrations add CreateUsersTable --project TarefasAPI.Infraestructure --startup-project TarefasAPI
dotnet ef database update              --project TarefasAPI.Infraestructure --startup-project TarefasAPI
```

---

## Passo 4 — Infra: corrigir o `UserRepository`
O `SaveChangesAsync()` hoje lança `NotImplementedException`. Trocar por:

**`TarefasAPI.Infraestructure/Repositories/UserRepository.cs`**
```csharp
public async Task SaveChangesAsync()
{
    await _context.SaveChangesAsync();
}
```
> Dica: o método `Editar` chama `SaveChangesAsync()` por dentro — para manter o padrão
> dos outros repositórios (salvar só no Service), você pode remover esse `SaveChanges`
> de dentro do `Editar`. Não é obrigatório para a autenticação funcionar.

---

## Passo 5 — Application: gerador de token (JWT)

### 5a — Interface
**`TarefasAPI.Application/Services/Interfaces/ITokenService.cs`**
```csharp
using TarefasAPI.Domain.Entities;

namespace TarefasAPI.Application.Services.Interfaces
{
    public interface ITokenService
    {
        string GerarToken(User user);
    }
}
```

### 5b — Implementação
**`TarefasAPI.Application/Services/TokenService.cs`**
```csharp
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using TarefasAPI.Application.Services.Interfaces;
using TarefasAPI.Domain.Entities;

namespace TarefasAPI.Application.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GerarToken(User user)
        {
            var chave = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("name", user.Name)
            };

            var credenciais = new SigningCredentials(
                new SymmetricSecurityKey(chave),
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credenciais);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
```

---

## Passo 6 — Application: ajustar os DTOs
Nunca devolva a senha/hash. E o login devolve um **token**.

**`CadastrarUserResponseDTO.cs`** — remover `Password`:
```csharp
public class CadastrarUserResponseDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}
```

**`LoginUserResponseDTO.cs`** — `Id` vira propriedade, sai `Password`, entra `Token`:
```csharp
public class LoginUserResponseDTO
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public string Token { get; set; }
}
```

---

## Passo 7 — Application: implementar o `AuthenticationService`
Injetar o `ITokenService`, fazer hash no cadastro e verificar no login.

**`TarefasAPI.Application/Services/AuthenticationService.cs`**
```csharp
using TarefasAPI.Application.DTOs;
using TarefasAPI.Application.Services.Interfaces;
using TarefasAPI.Domain.Entities;
using TarefasAPI.Domain.Repositories;

namespace TarefasAPI.Application.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _repository;
        private readonly ITokenService _tokenService;

        public AuthenticationService(IUserRepository repository, ITokenService tokenService)
        {
            _repository = repository;
            _tokenService = tokenService;
        }

        public async Task<CadastrarUserResponseDTO> Cadastrar(CadastrarUserRequestDTO dto)
        {
            var existente = await _repository.BuscarPorEmail(dto.Email);
            if (existente != null)
                throw new Exception("Já existe um usuário com este e-mail.");

            var hash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var user = new User(dto.Name, dto.Email, hash);

            await _repository.Criar(user);
            await _repository.SaveChangesAsync();

            return new CadastrarUserResponseDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };
        }

        public async Task<LoginUserResponseDTO> Login(LoginUserRequestDTO dto)
        {
            var user = await _repository.BuscarPorEmail(dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new Exception("E-mail ou senha inválidos.");

            var token = _tokenService.GerarToken(user);

            return new LoginUserResponseDTO
            {
                Id = user.Id,
                Email = user.Email,
                Token = token
            };
        }
    }
}
```

---

## Passo 8 — API: corrigir o `AuthenticationController`
Dois problemas hoje: as actions têm **a mesma rota** (`[HttpPost]`) e **falta o `await`**.

**`TarefasAPI/Controllers/AuthenticationController.cs`**
```csharp
using Microsoft.AspNetCore.Mvc;
using TarefasAPI.Application.DTOs;
using TarefasAPI.Application.Services.Interfaces;

namespace TarefasAPI.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;

    public AuthenticationController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> CadastrarUser([FromBody] CadastrarUserRequestDTO dto)
    {
        var user = await _authenticationService.Cadastrar(dto);
        return CreatedAtAction(nameof(CadastrarUser), new { id = user.Id }, user);
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginUser([FromBody] LoginUserRequestDTO dto)
    {
        var token = await _authenticationService.Login(dto);
        return Ok(token);
    }
}
```

---

## Passo 9 — Config: `appsettings.json`
Adicionar a seção `Jwt` (a `Key` precisa ter no mínimo 32 caracteres):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TarefasDB;Trusted_Connection=true;Encrypt=false;"
  },
  "Jwt": {
    "Key": "minha-chave-super-secreta-com-no-minimo-32-caracteres",
    "Issuer": "TarefasAPI",
    "Audience": "TarefasAPI"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

---

## Passo 10 — API: configurar o JWT no `Program.cs`
Três mudanças.

**a)** Registrar o `TokenService` no DI (junto dos outros `AddScoped`):
```csharp
builder.Services.AddScoped<ITokenService, TokenService>();
```

**b)** Configurar a autenticação JWT (antes do `builder.Build()`):
```csharp
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
// ...

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });
```

**c)** No pipeline, `UseAuthentication()` **antes** de `UseAuthorization()`:
```csharp
app.UseHttpsRedirection();

app.UseAuthentication();   // quem é você?  (NOVO — tem que vir antes)
app.UseAuthorization();    // você pode?

app.MapControllers();
app.Run();
```

---

## Passo 11 — Proteger endpoints
Marque o que exige login com `[Authorize]`. Ex.: no topo do
[`TarefasController`](../TarefasAPI/Controllers/TarefasController.cs):
```csharp
using Microsoft.AspNetCore.Authorization;
// ...

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class TarefasController : ControllerBase
```
O `AuthenticationController` fica público (sem `[Authorize]`).

---

## Como testar
1. `dotnet run --project TarefasAPI`
2. `POST /api/v1/authentication/cadastrar` com `{ "name", "email", "password" }`
3. `POST /api/v1/authentication/login` → copie o `token` da resposta
4. Chame `GET /api/v1/tarefas` com o header:
   `Authorization: Bearer <token>` → deve passar; sem o header → **401**.

### Fluxo final
```
POST /api/v1/authentication/cadastrar → cria User (senha vira hash BCrypt)
POST /api/v1/authentication/login     → confere hash → gera JWT → devolve token
GET  /api/v1/tarefas   [Authorize]    → só passa com Authorization: Bearer <token>
```
