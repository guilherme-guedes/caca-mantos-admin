using CacaMantos.Admin.Core.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.Core.Infra
{
    public sealed class ContextoBanco : DbContext
    {
        public DbSet<Time> Times { get; set; }
        public DbSet<Loja> Lojas { get; set; }
        public DbSet<Template> Templates { get; set; }
        public DbSet<TemplateLoja> TemplatesLojas { get; set; }
        public DbSet<OutboxAlteracao> OutboxAlteracoes { get; set; }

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
