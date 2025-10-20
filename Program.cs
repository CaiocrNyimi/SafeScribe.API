using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using System.Text;
using SafeScribe.API.Services;
using SafeScribe.API.Middleware;
using SafeScribe.API.DTOs;

var builder = WebApplication.CreateBuilder(args);

// Adiciona os serviços de controllers
builder.Services.AddControllers();

// Carrega configurações do JWT a partir do appsettings.json
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings["Key"];

// Garante que a chave JWT esteja presente
if (string.IsNullOrEmpty(secretKey))
    throw new InvalidOperationException("JWT Key não configurada.");

// Configura autenticação JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, // Verifica se o emissor do token é o mesmo configurado
            ValidateAudience = true, // Verifica se a audiência do token é a mesma configurada
            ValidateLifetime = true, // Verifica se o token está no prazo de validade
            ValidateIssuerSigningKey = true, // Verifica se a assinatura do token é válida com base na chave fornecida
            ValidIssuer = jwtSettings["Issuer"], // Define o emissor esperado
            ValidAudience = jwtSettings["Audience"], // Define a audiência esperada
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)) // Define a chave secreta usada para validar a assinatura do token
        };
    });

// Adiciona suporte à autorização baseada em roles
builder.Services.AddAuthorization();

// Registra serviços personalizados
builder.Services.AddSingleton<ITokenBlacklistService, InMemoryTokenBlacklistService>();
builder.Services.AddScoped<ITokenService, TokenService>();

// Configura o Swagger com suporte à autenticação JWT e exemplos automáticos
builder.Services.AddSwaggerGen(options =>
{
    // Define o esquema de segurança JWT para o Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira o token JWT no formato: Bearer {seu_token}"
    });

    // Aplica o esquema de segurança a todas as operações
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    // Exemplo automático para registro de usuário
    options.MapType<UserRegisterDto>(() => new OpenApiSchema
    {
        Example = new OpenApiObject
        {
            ["username"] = new OpenApiString("admin_user"),
            ["password"] = new OpenApiString("senhaForte456"),
            ["role"] = new OpenApiString("Admin")
        }
    });

    // Exemplo automático para login
    options.MapType<LoginRequestDto>(() => new OpenApiSchema
    {
        Example = new OpenApiObject
        {
            ["username"] = new OpenApiString("admin_user"),
            ["password"] = new OpenApiString("senhaForte456")
        }
    });

    // Exemplo automático para criação de nota
    options.MapType<NoteCreateDto>(() => new OpenApiSchema
    {
        Example = new OpenApiObject
        {
            ["title"] = new OpenApiString("Minha primeira nota"),
            ["content"] = new OpenApiString("Conteúdo secreto da nota.")
        }
    });
});

var app = builder.Build();

// Ativa o Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

// Ativa autenticação JWT
app.UseAuthentication();

// Middleware personalizado para verificar tokens na blacklist
app.UseMiddleware<JwtBlacklistMiddleware>();

// Ativa autorização baseada em roles
app.UseAuthorization();

// Mapeia os endpoints dos controllers
app.MapControllers();

// Inicia a aplicação
app.Run();