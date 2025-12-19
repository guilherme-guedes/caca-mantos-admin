using System.Globalization;

using CacaMantos.Admin.API.Application.Mapping.ToDomain;
using CacaMantos.Admin.API.Application.Services;
using CacaMantos.Admin.API.Domain.IRepositories;
using CacaMantos.Admin.API.Infra.Data;
using CacaMantos.Admin.API.Infra.Data.Helper;
using CacaMantos.Admin.API.Infra.Data.Mapping.Entities;
using CacaMantos.Admin.API.Infra.Data.Repositories;
using CacaMantos.Admin.API.Presentation.Middlewares;
using FastEndpoints;
using Mapster;

using MapsterMapper;

using Microsoft.EntityFrameworkCore;

using Prometheus;

using Serilog;

namespace CacaMantos.Admin.API
{
    public partial class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            AdicionarInputsConfiguracao(args, builder);

            try
            {
                ConfigurarLogging(builder);

                RegistrarInfraestrutura(builder);
                RegistrarAplicacao(builder);
                RegistrarMappers(builder);

                builder.Services.AddCors(options =>
                {
                    options.AddPolicy(name: "Dev", builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
                });

                builder.Services.AddFastEndpoints();

                var app = builder.Build();

                if (app.Environment.IsDevelopment())
                    app.UseCors("Dev");

                //if (!app.Environment.IsDevelopment())
                app.UseHttpsRedirection();
                app.UseMiddleware<TracingMiddleware>();
                app.UseSerilogRequestLogging();
                app.UseMiddleware<ErrorHandlingMiddleware>();

                app.UseRouting();
                app.UseHttpMetrics();

                app.UseFastEndpoints();


                app.MapMetrics();
                app.Run();
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static void ConfigurarLogging(WebApplicationBuilder builder)
        {
            Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(builder.Configuration)
                                                                            .Enrich.FromLogContext()
                                                                            .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] (CorrId={CorrelationId}, ReqId={RequestId}) {Message:lj}{NewLine}{Exception}", formatProvider: CultureInfo.InvariantCulture)
                                                                            .CreateLogger();
                                                                            
            builder.Host.UseSerilog();
        }

        private static void AdicionarInputsConfiguracao(string[] args, WebApplicationBuilder builder)
        {
            builder.Configuration
                            .SetBasePath(builder.Environment.ContentRootPath)
                            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                            .AddJsonFile($"appsettings.Local.json", optional: true)
                            .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
                            .AddEnvironmentVariables()
                            .AddCommandLine(args);
        }

        private static void RegistrarMappers(WebApplicationBuilder builder)
        {
            builder.Services.AddMapster();
            builder.Services.AddSingleton(TypeAdapterConfig.GlobalSettings);
            builder.Services.AddScoped<MapsterMapper.IMapper, MapsterMapper.ServiceMapper>();
        }

        private static void RegistrarAplicacao(WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<TimeApplicationService>();
            builder.Services.AddScoped<LojaApplicationService>();
            builder.Services.AddScoped<DashboardApplicationService>();
        }

        private static void RegistrarInfraestrutura(WebApplicationBuilder builder)
        {
            builder.Services.AddDbContext<ContextoBanco>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("BancoDados")));

            builder.Services.AddScoped<IRepositorioUtils, RepositorioUtils>();
            builder.Services.AddScoped<ILojaRepository, LojaRepository>();
            builder.Services.AddScoped<ITimeRepository, TimeRepository>();

            new TimeMap().Register(TypeAdapterConfig.GlobalSettings);
            new LojaMap().Register(TypeAdapterConfig.GlobalSettings);
            new PesquisaDTOMappings().Register(TypeAdapterConfig.GlobalSettings);
        }
    }
}
