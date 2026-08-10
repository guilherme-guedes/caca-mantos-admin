using CacaMantos.Admin.Core.Infra;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Immutable;

namespace CacaMantos.Admin.API.IntegrationTests
{
    public class WebApplicationTestFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            ArgumentNullException.ThrowIfNull(builder);

            builder.ConfigureServices(services =>
            {
                var descriptor = services.Where(d =>
                                            d.ServiceType.FullName?.Contains("ContextoBanco", StringComparison.InvariantCulture) == true ||
                                            d.ServiceType.FullName?.Contains("DbContext", StringComparison.InvariantCulture) == true)
                                        .ToImmutableList();
                foreach (var d in descriptor)
                    services.Remove(d);

                services.AddDbContext<ContextoBanco>(options => options.UseInMemoryDatabase("TestDb"));

                using (var scope = services.BuildServiceProvider().CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ContextoBanco>();
                    db.Database.EnsureCreated();
                    Task.WaitAll(InicializarDados(db));
                }
            });

            base.ConfigureWebHost(builder);
        }

        private async Task InicializarDados(ContextoBanco db)
        {
            await InicializarTimes(db);
            await db.SaveChangesAsync();
            await InicializarLojas(db);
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
    }
}
