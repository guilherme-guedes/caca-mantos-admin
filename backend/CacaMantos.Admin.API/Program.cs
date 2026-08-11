using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Features.Dashboard.ObterQuantidadeLojas;
using CacaMantos.Admin.API.Features.Dashboard.ObterQuantidadeTimes;
using CacaMantos.Admin.API.Features.Lojas.AtualizarLoja;
using CacaMantos.Admin.API.Features.Lojas.ConsultarLojas;
using CacaMantos.Admin.API.Features.Lojas.CriarLoja;
using CacaMantos.Admin.API.Features.Lojas.DeletarLoja;
using CacaMantos.Admin.API.Features.Lojas.ObterLoja;
using CacaMantos.Admin.API.Features.Templates.AtualizarTemplate;
using CacaMantos.Admin.API.Features.Templates.ConsultarTemplates;
using CacaMantos.Admin.API.Features.Templates.CriarTemplate;
using CacaMantos.Admin.API.Features.Templates.DeletarTemplate;
using CacaMantos.Admin.API.Features.Templates.ObterTemplate;
using CacaMantos.Admin.API.Features.Times.AtualizarTime;
using CacaMantos.Admin.API.Features.Times.ConsultarTimes;
using CacaMantos.Admin.API.Features.Times.CriarTime;
using CacaMantos.Admin.API.Features.Times.DeletarTime;
using CacaMantos.Admin.API.Features.Times.ObterTime;
using CacaMantos.Admin.API.Middlewares;
using CacaMantos.Admin.Core.Infra;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Prometheus;
using Serilog;
using Serilog.Events;

namespace CacaMantos.Admin.API
{
    public partial class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            AdicionarInputsConfiguracao(args, builder);

            try
            {
                ConfigurarLogging(builder);

                RegistrarInfraestrutura(builder);
                RegistrarHandlers(builder);
                RegistrarValidadores(builder);

                RegistrarEndpoints(builder);

                ConfigurarCors(builder);

                WebApplication app = builder.Build();

                if (DesenvolvimentoOuLocal(app))
                    app.UseCors("Dev");
                else
                    app.UseHttpsRedirection();

                app.UseMiddleware<TracingMiddleware>();
                app.UseSerilogRequestLogging(options =>
                {
                    options.GetLevel = (httpContext, _, exception) =>
                        exception != null || httpContext.Response.StatusCode >= 500 ? LogEventLevel.Error
                        : httpContext.Response.StatusCode >= 400 ? LogEventLevel.Warning
                        : LogEventLevel.Information;
                });
                app.UseMiddleware<ErrorHandlingMiddleware>();

                app.UseRouting();
                app.UseHttpMetrics();

                app.MapApiEndpoints();
                app.MapMetrics();
                app.Run();
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static void RegistrarEndpoints(WebApplicationBuilder builder)
        {
            builder.Services.RegisterApiEndpointsFromAssemblyContaining<Program>();
        }

        private static void ConfigurarCors(WebApplicationBuilder builder)
        {
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: "Dev", policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
            });
        }

        private static bool DesenvolvimentoOuLocal(WebApplication app) =>
            app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local");        

        private static void ConfigurarLogging(WebApplicationBuilder builder)
        {
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .CreateLogger();

            builder.Host.UseSerilog();
        }

        private static void AdicionarInputsConfiguracao(string[] args, WebApplicationBuilder builder)
        {
            builder.Configuration
                .SetBasePath(builder.Environment.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile("appsettings.Local.json", optional: true)
                .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
                .AddEnvironmentVariables()
                .AddCommandLine(args);
        }

        private static void RegistrarInfraestrutura(WebApplicationBuilder builder)
        {
            string? connectionString = builder.Configuration.GetConnectionString("BancoDados");
            builder.Services.AddDbContext<ContextoBanco>(options => options.UseNpgsql(connectionString));

            if (!string.IsNullOrWhiteSpace(connectionString))
                Log.Information("API usando banco {NomeBanco}.", new NpgsqlConnectionStringBuilder(connectionString).Database);
        }

        private static void RegistrarHandlers(WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<ConsultarTimesHandler>();
            builder.Services.AddScoped<ObterTimeHandler>();
            builder.Services.AddScoped<CriarTimeHandler>();
            builder.Services.AddScoped<AtualizarTimeHandler>();
            builder.Services.AddScoped<DeletarTimeHandler>();

            builder.Services.AddScoped<ConsultarLojasHandler>();
            builder.Services.AddScoped<ObterLojaHandler>();
            builder.Services.AddScoped<CriarLojaHandler>();
            builder.Services.AddScoped<AtualizarLojaHandler>();
            builder.Services.AddScoped<DeletarLojaHandler>();

            builder.Services.AddScoped<ConsultarTemplatesHandler>();
            builder.Services.AddScoped<ObterTemplateHandler>();
            builder.Services.AddScoped<CriarTemplateHandler>();
            builder.Services.AddScoped<AtualizarTemplateHandler>();
            builder.Services.AddScoped<DeletarTemplateHandler>();

            builder.Services.AddScoped<ObterQuantidadeLojasHandler>();
            builder.Services.AddScoped<ObterQuantidadeTimesHandler>();
        }

        private static void RegistrarValidadores(WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<IValidator<CriarLojaRequest>, CriarLojaValidator>();
            builder.Services.AddScoped<IValidator<AtualizarLojaRequest>, AtualizarLojaValidator>();

            builder.Services.AddScoped<IValidator<CriarTimeRequest>, CriarTimeValidator>();
            builder.Services.AddScoped<IValidator<AtualizarTimeRequest>, AtualizarTimeValidator>();

            builder.Services.AddScoped<IValidator<CriarTemplateRequest>, CriarTemplateValidator>();
            builder.Services.AddScoped<IValidator<AtualizarTemplateRequest>, AtualizarTemplateValidator>();
        }
    }
}
