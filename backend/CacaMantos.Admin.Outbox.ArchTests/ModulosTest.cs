using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace CacaMantos.Admin.Outbox.ArchTests;

public class ModulosTest
{
    private static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies(typeof(RabbitMqPublicadorOptions).Assembly, typeof(Loja).Assembly)
        .Build();

    [Fact]
    public void Outbox_NaoPodemChamar_MediatR()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.Outbox.*")
            .Should()
            .NotDependOnAny(Classes()
                .That()
                .ResideInNamespaceMatching("MediatR.*"))
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void Outbox_NaoPodemChamar_AutoMapper()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.Outbox.*")
            .Should()
            .NotDependOnAny(Classes()
                .That()
                .ResideInNamespaceMatching("AutoMapper.*"))
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void RabbitMQ_ApenasEm_ProdutorInfraOuConsumidor()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.Outbox.*")
            .And()
            .DoNotResideInNamespaceMatching("CacaMantos.Admin.Outbox.Produtor.Infra.Mensageria.*")
            .And()
            .DoNotResideInNamespaceMatching("CacaMantos.Admin.Outbox.Consumidor.*")
            .Should()
            .NotDependOnAny(Classes()
                .That()
                .ResideInNamespaceMatching("RabbitMQ.*"));

        rule.Check(Architecture);
    }

    [Fact]
    public void Redis_ApenasEm_ConsumidorInfraCache()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.Outbox.*")
            .And()
            .DoNotResideInNamespaceMatching("CacaMantos.Admin.Outbox.Consumidor.Infra.Cache.*")
            .Should()
            .NotDependOnAny(Classes()
                .That()
                .ResideInNamespaceMatching("StackExchange.Redis.*"));

        rule.Check(Architecture);
    }
}
