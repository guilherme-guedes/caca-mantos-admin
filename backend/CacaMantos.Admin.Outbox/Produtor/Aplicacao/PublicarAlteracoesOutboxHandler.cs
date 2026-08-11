using CacaMantos.Admin.Core.Dominio.Entidades;
using CacaMantos.Admin.Core.Infra;
using CacaMantos.Admin.Outbox.Produtor.Config;
using CacaMantos.Admin.Outbox.Produtor.Infra.Mensageria;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CacaMantos.Admin.Outbox.Produtor.Aplicacao
{
    internal sealed class PublicarAlteracoesOutboxHandler(
        ContextoBanco db,
        IPublicadorAlteracoes publicador,
        IOptions<OutboxOptions> options,
        ILogger<PublicarAlteracoesOutboxHandler> logger)
    {
        public async Task ExecutarAsync(CancellationToken cancellationToken = default)
        {
            int lote = options.Value.TamanhoLote;
            DateTime agora = DateTime.UtcNow;

            await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transacao = await db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

            List<OutboxAlteracao> pendentes = await db.OutboxAlteracoes
                .FromSqlInterpolated($@"
                    SELECT id, tipo, id_agregado, payload, criado_em, disponivel_em, publicado_em, tentativas, erro
                    FROM admin.outbox_alteracoes
                    WHERE publicado_em IS NULL AND disponivel_em <= {agora}
                    ORDER BY criado_em
                    LIMIT {lote}
                    FOR UPDATE SKIP LOCKED")
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            if (pendentes.Count == 0)
            {
                await transacao.RollbackAsync(cancellationToken).ConfigureAwait(false);
                return;
            }

            foreach (OutboxAlteracao alteracao in pendentes)
            {
                try
                {
                    await publicador.PublicarAsync(alteracao, cancellationToken).ConfigureAwait(false);
                    alteracao.PublicadoEm = DateTime.UtcNow;
                    alteracao.Erro = null;
                }
                catch (Exception ex)
                {
                    alteracao.Tentativas++;
                    alteracao.Erro = ex.Message.Length > 2000 ? ex.Message[..2000] : ex.Message;
                    alteracao.DisponivelEm = DateTime.UtcNow.AddSeconds(CalcularBackoffSegundos(alteracao.Tentativas));
                    logger.LogError(ex, "Falha ao publicar alteração {IdOutbox} tipo {Tipo}", alteracao.Id, alteracao.Tipo);
                }
            }

            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transacao.CommitAsync(cancellationToken).ConfigureAwait(false);

            int publicadas = pendentes.Count(p => p.PublicadoEm is not null);
            if (publicadas > 0)
                logger.LogInformation("Publicadas {Quantidade} alterações no outbox.", publicadas);
        }

        internal static int CalcularBackoffSegundos(int tentativas) => Math.Min(300, (int)Math.Pow(2, tentativas) * 5);
    }
}
