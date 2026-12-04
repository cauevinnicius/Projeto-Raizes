using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RaizesDoNordeste.API.Extensions;
using RaizesDoNordeste.API.Middleware;
using RaizesDoNordeste.API.Swagger;
using RaizesDoNordeste.Application.Services;
using RaizesDoNordeste.Application.Settings;
using RaizesDoNordeste.Infrastructure;
using RaizesDoNordeste.Infrastructure.Data;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Configurações
var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>() ?? new JwtSettings();
if (string.IsNullOrWhiteSpace(jwtSettings.Secret) || jwtSettings.Secret.Length < 32)
    throw new InvalidOperationException("Configure 'Jwt:Secret' com no mínimo 32 caracteres (appsettings ou variável de ambiente Jwt__Secret).");

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
builder.Services.Configure<PagamentoSettings>(builder.Configuration.GetSection(PagamentoSettings.SectionName));

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=raizes.db";

// Banco de dados
builder.Services.AddDbContext<RaizesDbContext>(options => options.UseSqlite(connectionString));

// Usuários e senhas (Identity)
builder.Services.AddIdentityCore<IdentityUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<RaizesDbContext>();

// Repositórios e serviços
builder.Services.AddRepositorios();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UnidadeService>();
builder.Services.AddScoped<ProdutoService>();
builder.Services.AddScoped<PedidoService>();
builder.Services.AddScoped<PagamentoService>();

// Login com JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        // 401 e 403 também usam nosso formato de erro
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(ErroResponseFactory.Criar(
                    context.HttpContext, "UnauthorizedError", "Token de acesso ausente, inválido ou expirado."));
            },
            OnForbidden = async context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(ErroResponseFactory.Criar(
                    context.HttpContext, "ForbiddenError", "Seu perfil não tem permissão para acessar este recurso."));
            }
        };
    });

builder.Services.AddAuthorization();

// Controllers
builder.Services.AddControllers(options =>
    {
        // mensagens de erro da query string em português
        var m = options.ModelBindingMessageProvider;
        m.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"O valor '{valor}' é inválido para {campo}");
        m.SetValueIsInvalidAccessor(valor => $"O valor '{valor}' é inválido");
        m.SetValueMustBeANumberAccessor(campo => $"{campo} deve ser um número");
        m.SetMissingBindRequiredValueAccessor(campo => $"{campo} é obrigatório");
        m.SetValueMustNotBeNullAccessor(campo => $"{campo} não pode ser nulo");
        m.SetNonPropertyAttemptedValueIsInvalidAccessor(valor => $"O valor '{valor}' é inválido");
        m.SetUnknownValueIsInvalidAccessor(campo => $"Valor inválido para {campo}");
        m.SetMissingRequestBodyRequiredValueAccessor(() => "O corpo da requisição é obrigatório");
    })
    .AddJsonOptions(options =>
        // enums aparecem como texto no JSON (ex: "APP")
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)))
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
            new BadRequestObjectResult(ErroResponseFactory.Criar(
                context.HttpContext, "ValidationError", "Um ou mais campos são inválidos.",
                ErroResponseFactory.DetalhesDeValidacao(context.ModelState)));
    });

builder.Services.AddHealthChecks();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.OperationFilter<DescricaoEndpointFilter>();

    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Raízes do Nordeste - API",
        Version = "v1",
        Description = "API Back-End para a rede de lanchonetes Raízes do Nordeste"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Informe apenas o token JWT obtido em /api/auth/login",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Cria/atualiza o banco e insere os dados iniciais
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<RaizesDbContext>();
    await context.Database.MigrateAsync();
    await SeedData.SeedRolesAsync(services);
    await SeedData.SeedUsuariosAsync(services, app.Configuration);
    await SeedData.SeedInitialDataAsync(context);
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Swagger liberado em qualquer ambiente para a avaliação
app.UseSwagger();
app.UseSwaggerUI(c => c.DocumentTitle = "Raízes do Nordeste - API");

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapControllers();

app.Run();

public partial class Program { } // usado em testes de integração
