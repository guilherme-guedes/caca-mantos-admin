using CacaMantos.Admin.Core.Infra;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace CacaMantos.Admin.API.IntegrationTests
{
    public class WebApplicationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        private PostgreSqlContainer? postgres;
        private string? connectionString;

        public async Task InitializeAsync()
        {
            postgres = new PostgreSqlBuilder("postgres:16").Build();
            await postgres.StartAsync();
            connectionString = postgres.GetConnectionString();

            var options = new DbContextOptionsBuilder<ContextoBanco>()
                .UseNpgsql(connectionString)
                .Options;
            await using var db = new ContextoBanco(options);
            await db.Database.EnsureCreatedAsync();
            await InicializarDados(db);
        }

        async Task IAsyncLifetime.DisposeAsync()
        {
            if (postgres is not null)
            {
                await postgres.DisposeAsync();
                postgres = null;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && postgres is not null)
            {
                postgres.DisposeAsync().AsTask().GetAwaiter().GetResult();
                postgres = null;
            }
            base.Dispose(disposing);
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            ArgumentNullException.ThrowIfNull(builder);

            builder.ConfigureTestServices(services =>
            {
                var descriptors = services
                    .Where(d => d.ServiceType == typeof(ContextoBanco) || d.ServiceType == typeof(DbContextOptions<ContextoBanco>))
                    .ToList();
                foreach (var descriptor in descriptors)
                    services.Remove(descriptor);

                services.AddDbContext<ContextoBanco>(options => options.UseNpgsql(connectionString));
            });

            base.ConfigureWebHost(builder);
        }

        private async Task InicializarDados(ContextoBanco db)
        {
            await InicializarTimes(db);
            await db.SaveChangesAsync();
            await InicializarLojas(db);
            await db.SaveChangesAsync();
            await InicializarTemplates(db);
            await db.SaveChangesAsync();
        }

        private async static Task InicializarTimes(ContextoBanco db)
        {
            await db.Times.AddRangeAsync(
                new Time
                {
                    Id = Guid.Parse("6e6e5b37-dbc6-4d9c-8a1a-919ad93e978a"),
                    Nome = "Fluminense",
                    Ativo = true,
                    Destaque = true,
                    Identificador = "fluminense-rj",
                    NomeBusca = "fluminense"
                },
                new Time
                {
                    Id = Guid.Parse("0c1d4e1c-e89b-4bf2-a198-5273b30a6fff"),
                    Nome = "Botafogo",
                    Ativo = true,
                    Destaque = false,
                    Identificador = "botafogo-rj",
                    NomeBusca = "botafogo"
                });
        }

        private async static Task InicializarLojas(ContextoBanco db)
        {
            Time fluminense = await db.Times.FirstAsync(t => t.Id == Guid.Parse("6e6e5b37-dbc6-4d9c-8a1a-919ad93e978a"));
            Time botafogo = await db.Times.FirstAsync(t => t.Id == Guid.Parse("0c1d4e1c-e89b-4bf2-a198-5273b30a6fff"));

            await db.Lojas.AddRangeAsync(
                new Loja
                {
                    Id = Guid.Parse("5cf0ddff-8127-44b7-aefd-846314423575"),
                    Nome = "Fut Classics",
                    Identificador = "fut-classics",
                    Ativa = false,
                    Parceira = false,
                    Times = [fluminense]
                },
                new Loja
                {
                    Id = Guid.Parse("ddcd5d2a-bef9-475c-b297-1255c6fd42c1"),
                    Nome = "Memórias do Esporte",
                    Identificador = "memorias-do-esporte",
                    Ativa = true,
                    Parceira = true,
                    Times = [fluminense, botafogo]
                });
        }

        private async static Task InicializarTemplates(ContextoBanco db)
        {
            await db.Templates.AddAsync(new Template
            {
                Id = Guid.Parse("7a8b9c0d-1e2f-3a4b-5c6d-7e8f9a0b1c2d"),
                Nome = "Template Padrão"
            });
        }
    }
}
