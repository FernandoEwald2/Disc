using System.Threading.RateLimiting;
using Disc.Api.Models;
using Disc.Api.Repositories;
using Disc.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace Disc.Api.Configurations;

public static class ApiConfiguration
{
    public static IServiceCollection AddAplicacao(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<UsuarioRepository>();
        services.AddScoped<PerfilRepository>();
        services.AddScoped<EmpresaRepository>();
        services.AddScoped<DepartamentoRepository>();
        services.AddScoped<ColaboradorRepository>();
        services.AddScoped<AvaliacaoRepository>();
        services.AddScoped<DiscRepository>();
        services.AddScoped<JwtTokenService>();
        services.AddScoped<SessaoValidador>();
        services.AddScoped<AuthService>();
        services.AddScoped<UsuarioService>();
        services.AddScoped<PerfilService>();
        services.AddScoped<EmpresaService>();
        services.AddScoped<DepartamentoService>();
        services.AddScoped<ColaboradorService>();
        services.AddScoped<AvaliacaoService>();
        services.AddScoped<DashboardService>();
        services.AddScoped<CargoRepository>();
        services.AddScoped<CargoService>();
        services.AddScoped<LgpdService>();
        services.AddHostedService<RetencaoLgpdWorker>();
        services.AddSingleton<IEnvioEmail, EnvioEmailSmtp>();
        services.AddSingleton<ModelosEmail>();
        services.AddSingleton<FilaEmail>();
        services.AddHostedService<FilaEmailWorker>();
        services.AddScoped<LembreteService>();
        services.AddHostedService<LembreteWorker>();
        return services;
    }

    public static IServiceCollection AddJwt(this IServiceCollection services, IConfiguration configuration)
    {
        var chave = JwtTokenService.ObterChave(configuration);
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
        {
            o.MapInboundClaims = false;
            o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = JwtTokenService.Issuer,
                ValidAudience = JwtTokenService.Audience,
                IssuerSigningKey = chave,
                NameClaimType = "sub",
                RoleClaimType = "role",
                ClockSkew = TimeSpan.FromMinutes(1),
            };
            o.Events = new JwtBearerEvents
            {
                // Login encerrado por troca de senha, mudança de login ou inativação: responde 401
                OnTokenValidated = async ctx =>
                {
                    var validador = ctx.HttpContext.RequestServices.GetRequiredService<SessaoValidador>();
                    if (!await validador.ValidoAsync(ctx.Principal!)) ctx.Fail("Sessão encerrada.");
                },
            };
        });
        services.AddAuthorization();
        return services;
    }

    /// <summary>Limita tentativas de login e acessos ao questionário público por IP.</summary>
    public static IServiceCollection AddLimites(this IServiceCollection services)
    {
        services.AddRateLimiter(o =>
        {
            o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            o.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(
                ctx.Connection.RemoteIpAddress?.ToString() ?? "anon",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
            o.AddPolicy("publico", ctx => RateLimitPartition.GetFixedWindowLimiter(
                ctx.Connection.RemoteIpAddress?.ToString() ?? "anon",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 60, Window = TimeSpan.FromMinutes(1) }));
        });
        return services;
    }

    public static IServiceCollection AddSwaggerComJwt(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "DISC RH API", Version = "v1" });
            var esquema = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Informe apenas o token JWT retornado em /api/auth/login",
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" },
            };
            c.AddSecurityDefinition("Bearer", esquema);
            c.AddSecurityRequirement(new OpenApiSecurityRequirement { [esquema] = [] });
            var xml = Path.Combine(AppContext.BaseDirectory, "backend.xml");
            if (File.Exists(xml)) c.IncludeXmlComments(xml);
        });
        return services;
    }

    /// <summary>Converte exceções de negócio em respostas HTTP com mensagem amigável.</summary>
    public static IApplicationBuilder UseTratamentoDeErros(this IApplicationBuilder app) => app.Use(async (ctx, next) =>
    {
        try
        {
            await next();
        }
        catch (RegraNegocioException ex)
        {
            ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
            await ctx.Response.WriteAsJsonAsync(new ErroResponse(ex.Message));
        }
        catch (NaoEncontradoException ex)
        {
            ctx.Response.StatusCode = StatusCodes.Status404NotFound;
            await ctx.Response.WriteAsJsonAsync(new ErroResponse(ex.Message));
        }
    });
}
