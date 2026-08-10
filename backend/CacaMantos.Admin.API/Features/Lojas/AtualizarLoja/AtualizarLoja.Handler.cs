using CacaMantos.Admin.API.Common.DTO;
using CacaMantos.Admin.API.Common.Utils;
using CacaMantos.Admin.API.Features.Lojas.CriarLoja;
using CacaMantos.Admin.Core.Infra;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Lojas.AtualizarLoja
{
    internal sealed class AtualizarLojaHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(Guid id, AtualizarLojaRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            string? erro = CriarLojaHandler.Validar(request.Nome, request.Identificador, request.Times, request.Templates);
            if (erro is not null)
                return Results.BadRequest(new ErrorResponseDTO(StatusCodes.Status400BadRequest, erro));

            Loja loja = await db.Lojas
                .Include(l => l.Times)
                .Include(l => l.Templates)
                .FirstOrDefaultAsync(l => l.Id == id, cancellationToken)
                .ConfigureAwait(false)
                ?? throw new KeyNotFoundException($"Loja com ID {id} não encontrada.");

            List<Guid> idsTimes = CollectionsUtils.IsNullOrEmpty(request.Times)
                ? []
                : request.Times.Where(t => Guid.TryParse(t, out _)).Select(Guid.Parse).ToList();

            List<Time> times = idsTimes.Count == 0
                ? []
                : await db.Times.Where(t => idsTimes.Contains(t.Id)).ToListAsync(cancellationToken).ConfigureAwait(false);

            if (idsTimes.Count != times.Count)
                return Results.BadRequest(new ErrorResponseDTO(StatusCodes.Status400BadRequest, "Um ou mais times informados não foram encontrados."));

            List<string> idsTemplates = (request.Templates ?? []).Select(t => t.IdTemplate).Distinct().ToList();
            if (idsTemplates.Count > 0)
            {
                int qtd = await db.Templates.CountAsync(t => idsTemplates.Contains(t.Id.ToString()), cancellationToken).ConfigureAwait(false);
                if (qtd != idsTemplates.Count)
                    return Results.BadRequest(new ErrorResponseDTO(StatusCodes.Status400BadRequest, "Um ou mais templates informados não foram encontrados."));
            }

            loja.Nome = request.Nome.Trim();
            loja.Identificador = request.Identificador.Trim();
            loja.Parceira = request.Parceira;
            loja.Ativa = request.Ativa;
            loja.Times.Clear();
            foreach (Time time in times)
                loja.Times.Add(time);

            db.TemplatesLojas.RemoveRange(loja.Templates);
            loja.Templates.Clear();
            foreach (TemplateLojaRequest item in request.Templates ?? [])
            {
                loja.Templates.Add(new TemplateLoja
                {
                    IdLoja = id,
                    IdTemplate = new Guid(item.IdTemplate),
                    Site = item.Site.Trim(),
                    UrlBuscaTime = item.UrlBuscaTime.Trim(),
                    Ativo = item.Ativo,
                    Versao = item.Versao < 1 ? 1 : item.Versao
                });
            }

            await db.OutboxAlteracoes.AddAsync(OutboxAlteracao.ParaLojaSalva(loja, id), cancellationToken).ConfigureAwait(false);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            Loja atualizada = await db.Lojas.AsNoTracking()
                .Include(l => l.Times)
                .Include(l => l.Templates).ThenInclude(t => t.Template)
                .FirstAsync(l => l.Id == id, cancellationToken)
                .ConfigureAwait(false);

            return Results.Ok(atualizada.ParaResponse());
        }
    }
}
