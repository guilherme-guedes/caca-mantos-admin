using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using Microsoft.EntityFrameworkCore;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace CacaMantos.Admin.Outbox.ArchTests;

public class CamadasTest
{
    private static readonly Architecture Architecture = new ArchLoader()
        .LoadAssemblies(typeof(RabbitMqPublicadorOptions).Assembly, typeof(Loja).Assembly)
        .Build();

    [Fact]
    public void Produtor_NaoPodemChamar_Consumidor()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.Outbox.Produtor.*")
            .Should()
            .NotDependOnAny(Classes()
                .That()
                .ResideInNamespaceMatching("CacaMantos.Admin.Outbox.Consumidor.*"));

        rule.Check(Architecture);
    }

    [Fact]
    public void Consumidor_NaoPodemChamar_Produtor()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.Outbox.Consumidor.*")
            .Should()
            .NotDependOnAny(Classes()
                .That()
                .ResideInNamespaceMatching("CacaMantos.Admin.Outbox.Produtor.*"));

        rule.Check(Architecture);
    }

    [Fact]
    public void Outbox_NaoPodemChamar_API()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.Outbox.*")
            .Should()
            .NotDependOnAny(Classes()
                .That()
                .ResideInNamespaceMatching("CacaMantos.Admin.API.*"))
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void Outbox_NaoDeveDefinir_DbContext()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.Outbox.*")
            .Should()
            .NotBeAssignableTo(typeof(DbContext));

        rule.Check(Architecture);
    }

    [Fact]
    public void Outbox_NaoDeveDefinir_EntityTypeConfiguration()
    {
        var rule = Classes()
            .That()
            .ResideInNamespaceMatching("CacaMantos.Admin.Outbox.*")
            .Should()
            .NotImplementInterface(typeof(IEntityTypeConfiguration<>));

        rule.Check(Architecture);
    }
}
