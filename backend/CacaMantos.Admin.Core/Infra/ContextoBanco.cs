using CacaMantos.Admin.Core.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.Core.Infra
{
    public sealed class ContextoBanco : DbContext
    {
        public DbSet<Time> Times => Set<Time>();
        public DbSet<Loja> Lojas => Set<Loja>();
        public DbSet<Template> Templates => Set<Template>();
        public DbSet<TemplateLoja> TemplatesLojas => Set<TemplateLoja>();
        public DbSet<OutboxAlteracao> OutboxAlteracoes => Set<OutboxAlteracao>();

        public ContextoBanco(DbContextOptions<ContextoBanco> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("admin");
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContextoBanco).Assembly);
        }
    }
}
