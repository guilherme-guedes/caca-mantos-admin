using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using Microsoft.Extensions.Hosting;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace CacaMantos.Admin.Outbox.ArchTests;

public class ConvencoesTest
{
    private static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies(typeof(RabbitMqPublicadorOptions).Assembly, typeof(Loja).Assembly)
        .Build();

    [Fact]
    public void Handlers_DevemSerInternal()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.Outbox.*")
            .And()
            .HaveNameEndingWith("Handler")
            .Should()
            .BeInternal();

        rule.Check(Architecture);
    }

    [Fact]
    public void Workers_DevemHerdar_BackgroundService()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.Outbox.*")
            .And()
            .HaveNameEndingWith("Worker")
            .Should()
            .BeAssignableTo(typeof(BackgroundService));

        rule.Check(Architecture);
    }

    [Fact]
    public void ProcessadoresCache_DevemResidirEm_Consumidor()
    {
        var rule = Classes()
            .That()
            .ImplementInterface(typeof(IProcessadorCache))
            .Should()
            .ResideInNamespaceMatching("CacaMantos.Admin.Outbox.Consumidor.*");

        rule.Check(Architecture);
    }

    [Fact]
    public void Options_DevemTerSufixo()
    {
        var rule = Classes()
            .That()
            .ArePublic()
            .And()
            .ResideInNamespaceMatching("CacaMantos.Admin.Outbox.*.Config")
            .Or()
            .ArePublic()
            .And()
            .ResideInNamespace("CacaMantos.Admin.Outbox.Comum.Infra")
            .Should()
            .HaveNameEndingWith("Options");

        rule.Check(Architecture);
    }
}
