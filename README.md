# SafeScribe.API

API RESTful desenvolvida em ASP.NET Core para gerenciamento seguro de notas com autenticação JWT, controle de acesso por função e sistema de logout com blacklist de tokens.

---

## Membros do Grupo

| Nome                    | RM         |
|-------------------------|------------|
| Caio Cesar Rosa Nyimi   | RM556331   |
| Henzo Puchetti          | RM555179   |
| Luann Domingos Mariano  | RM558548   |

---

## Tecnologias Utilizadas

- .NET 8
- ASP.NET Core Web API
- JWT (JSON Web Tokens)
- Microsoft.AspNetCore.Authentication.JwtBearer
- BCrypt.Net para hash de senhas
- Swagger

---

## Estrutura do Projeto

- `Models/` → Entidades principais (`User`, `Note`)
- `DTOs/` → Objetos de transferência de dados (`UserRegisterDto`, `LoginRequestDto`, `NoteCreateDto`)
- `Services/` → Lógica de autenticação e blacklist (`TokenService`, `ITokenService`, `ITokenBlacklistService`)
- `Controllers/` → Endpoints REST (`AuthController`, `NotasController`)
- `Middleware/` → Middleware personalizado para blacklist (`JwtBlacklistMiddleware`)
- `Program.cs` → Configuração de serviços, autenticação, autorização e Swagger

---

## Autenticação e Autorização

- Autenticação via JWT
- Claims incluídas no token:
  - `UserId`
  - `Role`
  - `Jti` (JWT ID)
- Roles disponíveis:
  - `Leitor` → Visualiza apenas suas notas
  - `Editor` → Cria e edita suas próprias notas
  - `Admin` → Controle total sobre todas as notas

---

## Endpoints da API

### Autenticação

- `POST /api/v1/auth/registrar`  
  Registra um novo usuário  
  **Exemplo:**
  ```json
  {
    "username": "admin_user",
    "password": "senhaForte456",
    "role": "Admin"
  }
  ```

- `POST /api/v1/auth/login`
  Autentica e retorna um token JWT Exemplo:
  **Exemplo:**
  ```json
  {
    "username": "admin_user",
    "password": "senhaForte456"
  }
  ```

- `POST /api/v1/auth/logout`
  Adiciona o token à blacklist e invalida o acesso futuro


### Notas

- `POST /api/v1/notas`
  Cria uma nova nota (Editor/Admin)
  **Exemplo:**
  ```json
  {
    "title": "Minha primeira nota",
    "content": "Conteúdo secreto da nota."
  }
  ```

- `GET /api/v1/notas/{id}`
  Obtém uma nota (somente se for dono ou Admin)

- `PUT /api/v1/notas/{id}`
  Atualiza uma nota (somente se for dono ou Admin)
  **Exemplo:**
  ```json
  {
    "title": "Minha primeira nota",
    "content": "Conteúdo secreto da nota."
  }
  ```

- `DELETE /api/v1/notas/{id}`
  Apaga uma nota (somente Admin)

## Desafio Final: Logout com Blacklist

Implementado via ITokenBlacklistService e JwtBlacklistMiddleware.

Tokens adicionados à blacklist não podem ser reutilizados.

Middleware intercepta requisições e retorna 401 Unauthorized se o token estiver na blacklist.

## Como Executar

Clone o repositório:
```bash
    git clone https://github.com/CaiocrNyimi/SafeScribe.API.git
    cd SafeScribe.API
```

Execute a aplicação:
```bash
dotnet run
```

Acesse o Swagger:
```
    https://localhost:5000/swagger
```