using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;

using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace CacaMantos.Admin.API.ArchTests
{
    public class ModulosTest
    {
        private static readonly Architecture Architecture = new ArchLoader()
            .LoadAssemblies(typeof(Program).Assembly, typeof(Loja).Assembly)
            .Build();

        [Fact]
        public void Entidades_DevemSerIndependentes()
        {
            var rule = Classes()
                .That()
                .ResideInNamespace("CacaMantos.Admin.Core.Dominio.Entidades")
                .Should()
                .OnlyDependOn(Classes()
                    .That()
                    .ResideInNamespaceMatching("System.*")
                    .Or()
                    .ResideInNamespaceMatching("CacaMantos.Admin.Core.Dominio.*"));

            rule.Check(Architecture);
        }

        [Fact]
        public void Features_NaoPodemChamar_Middlewares()
        {
            var rule = Classes()
                .That()
                .ResideInNamespaceMatching("CacaMantos.Admin.API.Features.*")
                .Should()
                .NotDependOnAny(Classes()
                    .That()
                    .ResideInNamespaceMatching("CacaMantos.Admin.API.Middlewares.*"))
                .WithoutRequiringPositiveResults();

            rule.Check(Architecture);
        }
    }
}
