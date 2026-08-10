using System.Text.Json;
using CacaMantos.Admin.Core.Dominio.Entidades;
using CacaMantos.Admin.Core.Dominio.VOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CacaMantos.Admin.Core.Infra.Mapping
{
    public sealed class TimeMapping : IEntityTypeConfiguration<Time>
    {
        public void Configure(EntityTypeBuilder<Time> builder)
        {
            builder.ToTable("times");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).HasColumnName("id");
            builder.Property(t => t.Nome).HasColumnName("nome").IsRequired().HasMaxLength(50);
            builder.Property(t => t.Identificador).HasColumnName("identificador").IsRequired().HasMaxLength(40);
            builder.Property(t => t.NomeBusca).HasColumnName("nome_busca").IsRequired().HasMaxLength(40);
            builder.Property(t => t.Destaque).HasColumnName("destaque").HasDefaultValue(false);
            builder.Property(t => t.Ativo).HasColumnName("ativo").HasDefaultValue(true);
            builder.Property(t => t.Principal).HasColumnName("principal").HasDefaultValue(true);
            builder.Property(t => t.Termos)
                .HasColumnName("termos")
                .HasColumnType("character varying[]")
                .IsRequired(false)
                .HasConversion(
                    v => v.ToArray(),
                    v => v == null || v.Length == 0 ? new List<string>() : v.ToList())
                .Metadata.SetValueComparer(new ValueComparer<IList<string>>(
                    (a, b) => (a ?? Array.Empty<string>()).SequenceEqual(b ?? Array.Empty<string>()),
                    v => (v ?? Array.Empty<string>()).Aggregate(0, (h, s) => HashCode.Combine(h, s.GetHashCode(StringComparison.Ordinal))),
                    v => (v ?? Array.Empty<string>()).ToList()));

            builder.Property(t => t.IdTimePrincipal).HasColumnName("id_time_principal");

            builder.HasOne(t => t.TimePrincipal)
                .WithMany(t => t.Homonimos)
                .HasForeignKey(t => t.IdTimePrincipal)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired(false);

            builder.HasIndex(t => t.IdTimePrincipal);
            builder.HasIndex(t => t.Identificador);
            builder.HasIndex(t => t.Nome);
        }
    }

    public sealed class LojaMapping : IEntityTypeConfiguration<Loja>
    {
        public void Configure(EntityTypeBuilder<Loja> builder)
        {
            builder.ToTable("lojas");
            builder.HasKey(l => l.Id);
            builder.Property(l => l.Id).HasColumnName("id");
            builder.Property(l => l.Nome).HasColumnName("nome").IsRequired().HasMaxLength(50);
            builder.Property(l => l.Identificador).HasColumnName("identificador").IsRequired().HasMaxLength(50);
            builder.Property(l => l.Parceira).HasColumnName("parceira").HasDefaultValue(false);
            builder.Property(l => l.Ativa).HasColumnName("ativa").HasDefaultValue(true);

            builder.HasMany(l => l.Times)
                .WithMany(t => t.Lojas)
                .UsingEntity<Dictionary<string, object>>(
                    "times_lojas",
                    r => r.HasOne<Time>().WithMany().HasForeignKey("id_time").OnDelete(DeleteBehavior.Cascade),
                    l => l.HasOne<Loja>().WithMany().HasForeignKey("id_loja").OnDelete(DeleteBehavior.Cascade),
                    j =>
                    {
                        j.ToTable("times_lojas");
                        j.Property<Guid>("id").HasColumnName("id").ValueGeneratedOnAdd();
                        j.HasKey("id");
                    });

            builder.HasIndex(l => l.Nome);
            builder.HasIndex(l => l.Identificador);
        }
    }

    public sealed class TemplateMapping : IEntityTypeConfiguration<Template>
    {
        private static readonly JsonSerializerOptions JsonOptions = new();

        public void Configure(EntityTypeBuilder<Template> builder)
        {
            builder.ToTable("templates");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(t => t.Nome).HasColumnName("nome").IsRequired().HasMaxLength(50);

            ConfigurarSeletores(builder.Property(t => t.SeletoresPaginacao), "seletores_paginacao");
            ConfigurarSeletores(builder.Property(t => t.SeletoresGrupoProdutos), "seletores_grupo_produtos");
            ConfigurarSeletores(builder.Property(t => t.SeletoresTitulo), "seletores_titulo");
            ConfigurarSeletores(builder.Property(t => t.SeletoresUrl), "seletores_url");
            ConfigurarSeletores(builder.Property(t => t.SeletoresImagem), "seletores_imagem");
            ConfigurarSeletores(builder.Property(t => t.SeletoresPreco), "seletores_preco");
            ConfigurarSeletores(builder.Property(t => t.SeletoresProdutoIndisponivel), "seletores_produto_indisponivel");
            ConfigurarSeletores(builder.Property(t => t.SeletoresSemResultados), "seletores_sem_resultados");
            ConfigurarSeletores(builder.Property(t => t.SeletoresSemProximaPagina), "seletores_sem_proxima_pagina");

            builder.HasIndex(t => t.Nome);
        }

        private static void ConfigurarSeletores(PropertyBuilder<IList<Seletor>> property, string columnName)
        {
            property
                .HasColumnName(columnName)
                .HasColumnType("jsonb")
                .IsRequired()
                .HasConversion(
                    v => JsonSerializer.Serialize(v ?? new List<Seletor>(), JsonOptions),
                    v => string.IsNullOrWhiteSpace(v)
                        ? new List<Seletor>()
                        : JsonSerializer.Deserialize<List<Seletor>>(v, JsonOptions) ?? new List<Seletor>())
                .Metadata.SetValueComparer(new ValueComparer<IList<Seletor>>(
                    (a, b) => JsonSerializer.Serialize(a ?? new List<Seletor>(), JsonOptions) == JsonSerializer.Serialize(b ?? new List<Seletor>(), JsonOptions),
                    v => JsonSerializer.Serialize(v ?? new List<Seletor>(), JsonOptions).GetHashCode(StringComparison.Ordinal),
                    v => JsonSerializer.Deserialize<List<Seletor>>(JsonSerializer.Serialize(v ?? new List<Seletor>(), JsonOptions), JsonOptions) ?? new List<Seletor>()));
        }
    }

    public sealed class TemplateLojaMapping : IEntityTypeConfiguration<TemplateLoja>
    {
        public void Configure(EntityTypeBuilder<TemplateLoja> builder)
        {
            builder.ToTable("templates_lojas");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).HasColumnName("id").ValueGeneratedOnAdd();
            builder.Property(t => t.IdLoja).HasColumnName("id_loja");
            builder.Property(t => t.IdTemplate).HasColumnName("id_template");
            builder.Property(t => t.Site).HasColumnName("site").IsRequired().HasMaxLength(60);
            builder.Property(t => t.UrlBuscaTime).HasColumnName("url_busca_time").IsRequired().HasMaxLength(130);
            builder.Property(t => t.Ativo).HasColumnName("ativo").HasDefaultValue(true);
            builder.Property(t => t.Versao).HasColumnName("versao").HasDefaultValue(1);

            builder.HasOne(t => t.Loja)
                .WithMany(l => l.Templates)
                .HasForeignKey(t => t.IdLoja)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(t => t.Template)
                .WithMany(t => t.TemplatesLoja)
                .HasForeignKey(t => t.IdTemplate)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public sealed class OutboxAlteracaoMapping : IEntityTypeConfiguration<OutboxAlteracao>
    {
        public void Configure(EntityTypeBuilder<OutboxAlteracao> builder)
        {
            builder.ToTable("outbox_alteracoes");
            builder.HasKey(o => o.Id);
            builder.Property(o => o.Id).HasColumnName("id");
            builder.Property(o => o.Tipo).HasColumnName("tipo").IsRequired().HasMaxLength(80);
            builder.Property(o => o.IdAgregado).HasColumnName("id_agregado").IsRequired();
            builder.Property(o => o.Payload).HasColumnName("payload").HasColumnType("jsonb").IsRequired();
            builder.Property(o => o.CriadoEm).HasColumnName("criado_em").IsRequired();
            builder.Property(o => o.DisponivelEm).HasColumnName("disponivel_em").IsRequired();
            builder.Property(o => o.PublicadoEm).HasColumnName("publicado_em");
            builder.Property(o => o.Tentativas).HasColumnName("tentativas").HasDefaultValue(0);
            builder.Property(o => o.Erro).HasColumnName("erro");

            builder.HasIndex(o => new { o.DisponivelEm, o.CriadoEm })
                .HasFilter("publicado_em IS NULL")
                .HasDatabaseName("ix_outbox_alteracoes_pendentes");

            builder.HasIndex(o => o.IdAgregado)
                .HasDatabaseName("ix_outbox_alteracoes_agregado");
        }
    }
}
