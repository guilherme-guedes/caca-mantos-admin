using System.Collections.ObjectModel;
using CacaMantos.Admin.API.Features.Templates.AtualizarTemplate;
using CacaMantos.Admin.API.Features.Templates.CriarTemplate;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Templates
{
    internal static class TemplateMappings
    {
        public static Template ParaEntidade(this CriarTemplateRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            return new Template
            {
                Nome = request.Nome.Trim(),
                SeletoresPaginacao = request.SeletoresPaginacao.ParaEntidade(),
                SeletoresGrupoProdutos = request.SeletoresGrupoProdutos.ParaEntidade(),
                SeletoresTitulo = request.SeletoresTitulo.ParaEntidade(),
                SeletoresUrl = request.SeletoresUrl.ParaEntidade(),
                SeletoresImagem = request.SeletoresImagem.ParaEntidade(),
                SeletoresPreco = request.SeletoresPreco.ParaEntidade(),
                SeletoresProdutoIndisponivel = request.SeletoresProdutoIndisponivel.ParaEntidade(),
                SeletoresSemResultados = request.SeletoresSemResultados.ParaEntidade(),
                SeletoresSemProximaPagina = request.SeletoresSemProximaPagina.ParaEntidade()
            };
        }

        public static Template ParaEntidade(this AtualizarTemplateRequest request, Template template)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNull(template);

            template.Nome = request.Nome.Trim();
            template.SeletoresPaginacao = request.SeletoresPaginacao.ParaEntidade();
            template.SeletoresGrupoProdutos = request.SeletoresGrupoProdutos.ParaEntidade();
            template.SeletoresTitulo = request.SeletoresTitulo.ParaEntidade();
            template.SeletoresUrl = request.SeletoresUrl.ParaEntidade();
            template.SeletoresImagem = request.SeletoresImagem.ParaEntidade();
            template.SeletoresPreco = request.SeletoresPreco.ParaEntidade();
            template.SeletoresProdutoIndisponivel = request.SeletoresProdutoIndisponivel.ParaEntidade();
            template.SeletoresSemResultados = request.SeletoresSemResultados.ParaEntidade();
            template.SeletoresSemProximaPagina = request.SeletoresSemProximaPagina.ParaEntidade();
            return template;
        }

        public static IList<Seletor> ParaEntidade(this IList<SeletorDTO>? seletores)
        {
            if (seletores is null || seletores.Count == 0)
                return [];

            List<Seletor> resultado = [];
            foreach (SeletorDTO dto in seletores)
            {
                TipoSeletor tipo;
                if (Enum.TryParse(dto.Tipo, true, out TipoSeletor parsed))
                    tipo = parsed;
                else if (int.TryParse(dto.Tipo, out int tipoInt) && Enum.IsDefined(typeof(TipoSeletor), tipoInt))
                    tipo = (TipoSeletor)tipoInt;
                else
                    tipo = TipoSeletor.XPath;

                resultado.Add(new Seletor(tipo, dto.Expressao, dto.Prioridade));
            }

            return resultado;
        }

        public static TemplateResponse ParaResponse(this Template template)
        {
            ArgumentNullException.ThrowIfNull(template);

            return new TemplateResponse(
                template.Id.ToString(),
                template.Nome,
                template.SeletoresPaginacao.ParaResponse(),
                template.SeletoresGrupoProdutos.ParaResponse(),
                template.SeletoresTitulo.ParaResponse(),
                template.SeletoresUrl.ParaResponse(),
                template.SeletoresImagem.ParaResponse(),
                template.SeletoresPreco.ParaResponse(),
                template.SeletoresProdutoIndisponivel.ParaResponse(),
                template.SeletoresSemResultados.ParaResponse(),
                template.SeletoresSemProximaPagina.ParaResponse());
        }

        public static async Task<TemplateResponse?> ParaResponseDetalhada(this IQueryable<Template> query, Guid id, CancellationToken cancellationToken = default)
        {
            Template? template = await query.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
                .ConfigureAwait(false);

            return template?.ParaResponse();
        }

        private static ReadOnlyCollection<SeletorDTO> ParaResponse(this IEnumerable<Seletor>? seletores)
            => (seletores ?? []).Select(s => new SeletorDTO(s.Tipo.ToString(), s.Expressao, s.Prioridade)).ToList().AsReadOnly();
    }
}
