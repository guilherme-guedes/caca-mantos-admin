using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using CacaMantos.Admin.API.Common.Endpoints;
using FluentValidation;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace CacaMantos.Admin.API.ArchTests;

public class ConvencoesTest
{
    private static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies(typeof(Program).Assembly, typeof(Loja).Assembly)
        .Build();

    [Fact]
    public void Interfaces_DevemComecarComPrefixo_I()
    {
        var rule = Interfaces()
            .Should()
            .HaveNameStartingWith("I");

        rule.Check(Architecture);
    }

    [Fact]
    public void ClassesAbstratas_DevemTer_AbstractOuBase()
    {
        var rule = Classes()
            .That()
            .AreAbstract()
            .And()
            .AreNotSealed()
            .Should()
            .HaveNameContaining("Abstract")
            .OrShould()
            .HaveNameContaining("Base")
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void Endpoints_DevemTerSufixo()
    {
        var rule = Classes()
            .That()
            .AreAssignableTo(typeof(IApiEndpoint))
            .Should()
            .HaveNameEndingWith("Endpoint");

        rule.Check(Architecture);
    }

    [Fact]
    public void EndpointsEmFeatures_DevemImplementar_IApiEndpoint()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.API.Features.*")
            .And()
            .HaveNameEndingWith("Endpoint")
            .Should()
            .BeAssignableTo(typeof(IApiEndpoint));

        rule.Check(Architecture);
    }

    [Fact]
    public void HandlersEmFeatures_DevemResidirEm_Features()
    {
        var rule = Classes()
            .That()
            .HaveNameEndingWith("Handler")
            .Should()
            .ResideInNamespaceMatching("CacaMantos.Admin.API.Features.*");

        rule.Check(Architecture);
    }

    [Fact]
    public void ValidatorsEmFeatures_DevemTerSufixo_Validator()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.API.Features.*")
            .And()
            .AreAssignableTo(typeof(AbstractValidator<>))
            .Should()
            .HaveNameEndingWith("Validator");

        rule.Check(Architecture);
    }

    [Fact]
    public void MappingsEmFeatures_DevemSerStatic()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.API.Features.*")
            .And()
            .HaveNameEndingWith("Mappings")
            .Should()
            .BeAbstract()
            .AndShould()
            .BeSealed();

        rule.Check(Architecture);
    }

    [Fact]
    public void SliceEmFeatures_DevemSerInternal()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.API.Features.*")
            .And()
            .AreAssignableTo(typeof(IApiEndpoint))
            .Or()
            .HaveNameEndingWith("Handler")
            .Or()
            .HaveNameEndingWith("Mappings")
            .Or()
            .HaveNameEndingWith("Validator")
            .Should()
            .BeInternal();

        rule.Check(Architecture);
    }

    [Fact]
    public void DtosPublicosEmFeatures_DevemSerRecord()
    {
        var rule = Classes()
            .That()
            .ArePublic()
            .And()
            .ResideInNamespaceMatching("CacaMantos.Admin.API.Features.*")
            .And()
            .HaveNameEndingWith("Request")
            .Or()
            .ArePublic()
            .And()
            .ResideInNamespaceMatching("CacaMantos.Admin.API.Features.*")
            .And()
            .HaveNameEndingWith("Response")
            .Or()
            .ArePublic()
            .And()
            .ResideInNamespaceMatching("CacaMantos.Admin.API.Features.*")
            .And()
            .HaveNameEndingWith("DTO")
            .Should()
            .HavePropertyMemberWithName("EqualityContract");

        rule.Check(Architecture);
    }

    [Fact]
    public void Utils_DevemTerSufixo()
    {
        var rule = Classes()
            .That()
            .ResideInNamespace("CacaMantos.Admin.API.Common.Utils")
            .Should()
            .HaveNameEndingWith("Utils")
            .OrShould()
            .HaveNameEndingWith("Extensions");

        rule.Check(Architecture);
    }
}
