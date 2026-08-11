using CacaMantos.Admin.Core.Dominio.Entidades;
using CacaMantos.Admin.Core.Infra;
using CacaMantos.Admin.Outbox.Consumidor.Aplicacao;
using CacaMantos.Admin.Outbox.Consumidor.Aplicacao.Cache;
using CacaMantos.Admin.Outbox.Consumidor.Config;
using CacaMantos.Admin.Outbox.Consumidor.Infra.Cache;
using CacaMantos.Admin.Outbox.Produtor.Aplicacao;
using CacaMantos.Admin.Outbox.Produtor.Config;
using CacaMantos.Admin.Outbox.Produtor.Infra.Mensageria;
using CacaMantos.Admin.Outbox.Produtor.Workers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Serilog;
using StackExchange.Redis;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

ConfigurarParametros(builder);
ConfigurarLogging(builder);
ConfigurarContexto(builder);
ConfigurarRedis(builder);
ConfigurarPublicador(builder);
ConfigurarConsumidores(builder);

try
{
    IHost host = builder.Build();
    host.Run();
}
finally
{
    Log.CloseAndFlush();
}

static void ConfigurarLogging(HostApplicationBuilder builder)
{
    Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(builder.Configuration)
        .CreateLogger();

    builder.Logging.ClearProviders();
    builder.Services.AddSerilog();
}

static void ConfigurarParametros(HostApplicationBuilder builder)
{
    builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile("appsettings.Local.json", optional: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables();

    builder.Services.Configure<ConnectionStringsOptions>(builder.Configuration.GetSection(ConnectionStringsOptions.Secao));
    builder.Services.Configure<OutboxOptions>(builder.Configuration.GetSection(OutboxOptions.Secao));
    builder.Services.Configure<RabbitMqPublicadorOptions>(builder.Configuration.GetSection(RabbitMqPublicadorOptions.Secao));
    builder.Services.Configure<RabbitMqConsumidorCacheOptions>(builder.Configuration.GetSection(RabbitMqConsumidorCacheOptions.Secao));
    builder.Services.Configure<RedisOptions>(builder.Configuration.GetSection(RedisOptions.Secao));
}

static void ConfigurarRedis(HostApplicationBuilder builder)
{
    builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    {
        RedisOptions redis = sp.GetRequiredService<IOptions<RedisOptions>>().Value;
        return ConnectionMultiplexer.Connect(redis.ConnectionString);
    });
}

static void ConfigurarContexto(HostApplicationBuilder builder)
{
    builder.Services.AddDbContext<ContextoBanco>((sp, options) =>
    {
        ConnectionStringsOptions connectionStrings = sp.GetRequiredService<IOptions<ConnectionStringsOptions>>().Value;
        options.UseNpgsql(connectionStrings.BancoDados);
    });

    ConnectionStringsOptions? conexao = builder.Configuration.GetSection(ConnectionStringsOptions.Secao).Get<ConnectionStringsOptions>();
    if (conexao is not null)
        Log.Information("Outbox usando banco {NomeBanco}.", conexao.NomeBanco);
}

static void ConfigurarPublicador(HostApplicationBuilder builder)
{
    builder.Services.AddSingleton<PublicadorRabbitMq>();
    builder.Services.AddSingleton<IPublicadorAlteracoes>(sp => sp.GetRequiredService<PublicadorRabbitMq>());
    builder.Services.AddHostedService(sp => sp.GetRequiredService<PublicadorRabbitMq>());
    builder.Services.AddScoped<PublicarAlteracoesOutboxHandler>();
    builder.Services.AddHostedService<PublicadorOutboxWorker>();
}

static void ConfigurarConsumidores(HostApplicationBuilder builder)
{
    builder.Services.AddSingleton<ICache, CacheRedis>();
    builder.Services.AddScoped<ProcessadorCacheAlteracaoLoja>();
    builder.Services.AddScoped<ProcessadorCacheAlteracaoTemplate>();
    builder.Services.AddScoped<ProcessadorCacheTimes>();
    builder.Services.AddScoped<ProcessarAlteracaoCacheHandler>(sp =>
    {
        IReadOnlyDictionary<string, IProcessadorCache> processadores = new Dictionary<string, IProcessadorCache>
        {
            [OutboxAlteracao.TipoLojaSalva] = sp.GetRequiredService<ProcessadorCacheAlteracaoLoja>(),
            [OutboxAlteracao.TipoTimeSalvo] = sp.GetRequiredService<ProcessadorCacheTimes>(),
            [OutboxAlteracao.TipoTemplateSalvo] = sp.GetRequiredService<ProcessadorCacheAlteracaoTemplate>()
        };
        return new ProcessarAlteracaoCacheHandler(processadores, sp.GetRequiredService<ILogger<ProcessarAlteracaoCacheHandler>>());
    });
    builder.Services.AddHostedService<ConsumidorCacheWorker>();
}
