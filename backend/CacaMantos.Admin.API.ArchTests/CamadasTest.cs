using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using Microsoft.EntityFrameworkCore;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace CacaMantos.Admin.API.ArchTests;

public class CamadasTest
{
    private static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies(typeof(Program).Assembly, typeof(Loja).Assembly)
        .Build();

    [Fact]
    public void CoreDominio_NaoPodemChamar_CoreInfra()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.Core.Dominio.*")
            .Should()
            .NotDependOnAny(Classes()
                .That()
                .ResideInNamespaceMatching("CacaMantos.Admin.Core.Infra.*"));

        rule.Check(Architecture);
    }

    [Fact]
    public void CoreDominio_NaoPodemChamar_API()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.Core.Dominio.*")
            .Should()
            .NotDependOnAny(Classes()
                .That()
                .ResideInNamespaceMatching("CacaMantos.Admin.API.*"));

        rule.Check(Architecture);
    }

    [Fact]
    public void Core_NaoPodemChamar_Features()
    {
        var rule = Classes()
            .That()
            .ResideInAssembly(typeof(Loja).Assembly)
            .Should()
            .NotDependOnAny(Classes()
                .That()
                .ResideInNamespaceMatching("CacaMantos.Admin.API.Features.*"));

        rule.Check(Architecture);
    }

    [Fact]
    public void CoreInfra_NaoPodemChamar_Features()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.Core.Infra.*")
            .Should()
            .NotDependOnAny(Classes()
                .That()
                .ResideInNamespaceMatching("CacaMantos.Admin.API.Features.*"));

        rule.Check(Architecture);
    }

    [Fact]
    public void API_NaoPodemChamar_RabbitMQ()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.API.*")
            .Should()
            .NotDependOnAny(Classes()
                .That()
                .ResideInNamespaceMatching("RabbitMQ.*"))
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void CoreInfraMapping_DevemTerminarComSufixo_Mapping()
    {
        var rule = Classes()
            .That()
            .ResideInNamespace("CacaMantos.Admin.Core.Infra.Mapping")
            .Should()
            .HaveNameEndingWith("Mapping");

        rule.Check(Architecture);
    }

    [Fact]
    public void CoreInfraMapping_DevemImplementar_IEntityTypeConfiguration()
    {
        var rule = Classes()
            .That()
            .ResideInNamespace("CacaMantos.Admin.Core.Infra.Mapping")
            .Should()
            .ImplementInterface(typeof(IEntityTypeConfiguration<>));

        rule.Check(Architecture);
    }
}
