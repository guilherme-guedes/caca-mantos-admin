using System.Collections.ObjectModel;
using CacaMantos.Admin.API.Common.DTO;
using CacaMantos.Admin.API.Features.Lojas.AtualizarLoja;
using CacaMantos.Admin.API.Features.Lojas.CriarLoja;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Lojas
{
    internal static class LojaMappings
    {
        public static Loja ParaEntidade(this CriarLojaRequest request, Guid id, IList<Time> times)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNull(times);

            return new Loja
            {
                Id = id,
                Nome = request.Nome.Trim(),
                Identificador = request.Identificador.Trim(),
                Parceira = request.Parceira,
                Ativa = request.Ativa,
                Times = times.ToList(),
                Templates = (request.Templates ?? []).Select(t => t.ParaEntidade(id)).ToList()
            };
        }

        public static Loja ParaEntidade(this AtualizarLojaRequest request, Loja loja, IList<Time> times)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNull(loja);
            ArgumentNullException.ThrowIfNull(times);

            loja.Nome = request.Nome.Trim();
            loja.Identificador = request.Identificador.Trim();
            loja.Parceira = request.Parceira;
            loja.Ativa = request.Ativa;
            loja.Times.Clear();
            foreach (Time time in times)
                loja.Times.Add(time);

            loja.Templates.Clear();
            foreach (TemplateLojaRequest item in request.Templates ?? [])
                loja.Templates.Add(item.ParaEntidade(loja.Id));

            return loja;
        }

        public static TemplateLoja ParaEntidade(this TemplateLojaRequest request, Guid idLoja)
        {
            ArgumentNullException.ThrowIfNull(request);

            return new TemplateLoja
            {
                IdLoja = idLoja,
                IdTemplate = new Guid(request.IdTemplate),
                Site = request.Site.Trim(),
                UrlBuscaTime = request.UrlBuscaTime.Trim(),
                Ativo = request.Ativo,
                Versao = request.Versao < 1 ? 1 : request.Versao
            };
        }

        public static LojaResponse ParaResponse(this Loja loja)
        {
            ArgumentNullException.ThrowIfNull(loja);

            ReadOnlyCollection<TimeResumidoDTO> times = (loja.Times ?? [])
                .Select(t => new TimeResumidoDTO(t.Id.ToString(), t.Identificador))
                .ToList()
                .AsReadOnly();

            ReadOnlyCollection<TemplateLojaResponse> templates = (loja.Templates ?? [])
                .Select(t => t.ParaResponse())
                .ToList()
                .AsReadOnly();

            return new LojaResponse(loja.Id.ToString(), loja.Nome, loja.Identificador, loja.Parceira, loja.Ativa, times, templates);
        }

        public static TemplateLojaResponse ParaResponse(this TemplateLoja templateLoja)
        {
            ArgumentNullException.ThrowIfNull(templateLoja);

            TemplateResumoDTO? template = templateLoja.Template is null
                ? null
                : new TemplateResumoDTO(templateLoja.Template.Id.ToString(), templateLoja.Template.Nome);

            return new TemplateLojaResponse(
                templateLoja.Id,
                templateLoja.IdLoja.ToString(),
                templateLoja.IdTemplate.ToString(),
                templateLoja.Site,
                templateLoja.UrlBuscaTime,
                templateLoja.Ativo,
                templateLoja.Versao,
                template);
        }

        public static async Task<LojaResponse?> ParaResponseDetalhada(this IQueryable<Loja> query, Guid id, CancellationToken cancellationToken = default)
        {
            Loja? loja = await query.AsNoTracking()
                .Include(l => l.Times)
                .Include(l => l.Templates).ThenInclude(t => t.Template)
                .FirstOrDefaultAsync(l => l.Id == id, cancellationToken)
                .ConfigureAwait(false);

            return loja?.ParaResponse();
        }
    }
}
