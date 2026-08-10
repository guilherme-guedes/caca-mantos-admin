using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;

using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace CacaMantos.Admin.API.ArchTests;

public class CamadasTest
{
    private static readonly Architecture Architecture = new ArchLoader().LoadAssemblies(typeof(Program).Assembly).Build();

    [Fact]
    public void CamadaDominio_NaoPodemChamar_CamadaFeatures()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.API.Dominio.*")
            .Should()
            .NotDependOnAny(Classes()
                .That()
                .ResideInNamespaceMatching("CacaMantos.Admin.API.Features.*"))
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void CamadaDominio_NaoPodemChamar_CamadaInfra()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.API.Dominio.*")
            .Should()
            .NotDependOnAny(Classes()
                .That()
                .ResideInNamespaceMatching("CacaMantos.Admin.API.Infra.*"))
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void CamadaInfra_NaoPodemChamar_CamadaFeatures()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.API.Infra.*")
            .Should()
            .NotDependOnAny(Classes()
                .That()
                .ResideInNamespaceMatching("CacaMantos.Admin.API.Features.*"))
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }
}
