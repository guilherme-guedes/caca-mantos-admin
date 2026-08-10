using CacaMantos.Admin.API.Common.DTO;
using CacaMantos.Admin.API.Common.Utils;
using Microsoft.EntityFrameworkCore;
using CacaMantos.Admin.Core.Infra;

namespace CacaMantos.Admin.API.Features.Lojas.CriarLoja
{
    internal sealed class CriarLojaHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(CriarLojaRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            string? erro = Validar(request.Nome, request.Identificador, request.Times, request.Templates);
            if (erro is not null)
                return Results.BadRequest(new ErrorResponseDTO(StatusCodes.Status400BadRequest, erro));

            List<Guid> idsTimes = ParseIds(request.Times);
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

            Guid id = Guid.NewGuid();
            Loja loja = new()
            {
                Id = id,
                Nome = request.Nome.Trim(),
                Identificador = request.Identificador.Trim(),
                Parceira = request.Parceira,
                Ativa = request.Ativa,
                Times = times,
                Templates = (request.Templates ?? []).Select(t => new TemplateLoja
                {
                    IdLoja = id,
                    IdTemplate = new Guid(t.IdTemplate),
                    Site = t.Site.Trim(),
                    UrlBuscaTime = t.UrlBuscaTime.Trim(),
                    Ativo = t.Ativo,
                    Versao = t.Versao < 1 ? 1 : t.Versao
                }).ToList()
            };

            await db.Lojas.AddAsync(loja, cancellationToken).ConfigureAwait(false);
            await db.OutboxAlteracoes.AddAsync(OutboxAlteracao.ParaLojaSalva(loja, id), cancellationToken).ConfigureAwait(false);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            Loja criada = await db.Lojas.AsNoTracking()
                .Include(l => l.Times)
                .Include(l => l.Templates).ThenInclude(t => t.Template)
                .FirstAsync(l => l.Id == id, cancellationToken)
                .ConfigureAwait(false);

            return Results.Ok(criada.ParaResponse());
        }

        internal static string? Validar(string nome, string identificador, IList<string>? times, IList<TemplateLojaRequest>? templates)
        {
            if (string.IsNullOrWhiteSpace(nome))
                return "O nome da loja é obrigatório";
            if (nome.Length > 50)
                return "O nome da loja deve ter no máximo 50 caracteres";
            if (string.IsNullOrWhiteSpace(identificador))
                return "O identificador da loja é obrigatório";
            if (identificador.Length > 50)
                return "O identificador da loja deve ter no máximo 50 caracteres";

            foreach (TemplateLojaRequest item in templates ?? [])
            {
                if (string.IsNullOrWhiteSpace(item.IdTemplate))
                    return "O template é obrigatório";
                if (string.IsNullOrWhiteSpace(item.Site))
                    return "O site da loja é obrigatório";
                if (item.Site.Length > 60)
                    return "O site da loja deve ter no máximo 60 caracteres";
                if (!UrlUtils.UrlValida(item.Site))
                    return "O site da loja é inválido";
                if (string.IsNullOrWhiteSpace(item.UrlBuscaTime))
                    return "A URL de busca da loja é obrigatória";
                if (item.UrlBuscaTime.Length > 130)
                    return "A URL de busca da loja deve ter no máximo 130 caracteres";
                if (!UrlUtils.UrlValida(item.UrlBuscaTime))
                    return "A URL de busca da loja é inválida";
            }

            return null;
        }

        private static List<Guid> ParseIds(IList<string>? ids)
        {
            if (ids is null || ids.Count == 0)
                return [];
            return ids.Where(id => Guid.TryParse(id, out _)).Select(Guid.Parse).ToList();
        }
    }
}
