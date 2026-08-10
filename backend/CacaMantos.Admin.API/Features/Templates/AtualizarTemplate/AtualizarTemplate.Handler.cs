using CacaMantos.Admin.API.Common.DTO;
using CacaMantos.Admin.API.Features.Templates.CriarTemplate;
using CacaMantos.Admin.Core.Infra;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Templates.AtualizarTemplate
{
    internal sealed class AtualizarTemplateHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(Guid id, AtualizarTemplateRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            string? erro = CriarTemplateHandler.Validar(request.Nome);
            if (erro is not null)
                return Results.BadRequest(new ErrorResponseDTO(StatusCodes.Status400BadRequest, erro));

            Template template = await db.Templates.FirstOrDefaultAsync(t => t.Id == id, cancellationToken).ConfigureAwait(false)
                ?? throw new KeyNotFoundException($"Template com ID {id} não encontrado.");

            template.Nome = request.Nome.Trim();
            template.SeletoresPaginacao = TemplateResponseMapping.ParaDominio(request.SeletoresPaginacao);
            template.SeletoresGrupoProdutos = TemplateResponseMapping.ParaDominio(request.SeletoresGrupoProdutos);
            template.SeletoresTitulo = TemplateResponseMapping.ParaDominio(request.SeletoresTitulo);
            template.SeletoresUrl = TemplateResponseMapping.ParaDominio(request.SeletoresUrl);
            template.SeletoresImagem = TemplateResponseMapping.ParaDominio(request.SeletoresImagem);
            template.SeletoresPreco = TemplateResponseMapping.ParaDominio(request.SeletoresPreco);
            template.SeletoresProdutoIndisponivel = TemplateResponseMapping.ParaDominio(request.SeletoresProdutoIndisponivel);
            template.SeletoresSemResultados = TemplateResponseMapping.ParaDominio(request.SeletoresSemResultados);
            template.SeletoresSemProximaPagina = TemplateResponseMapping.ParaDominio(request.SeletoresSemProximaPagina);

            await db.OutboxAlteracoes.AddAsync(OutboxAlteracao.ParaTemplateSalvo(template, id), cancellationToken).ConfigureAwait(false);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return Results.Ok(template.ParaResponse());
        }
    }
}
