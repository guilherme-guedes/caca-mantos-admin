using CacaMantos.Admin.API.Common.DTO;
using Microsoft.EntityFrameworkCore.Storage;
using CacaMantos.Admin.Core.Infra;

namespace CacaMantos.Admin.API.Features.Templates.CriarTemplate
{
    internal sealed class CriarTemplateHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(CriarTemplateRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            string? erro = Validar(request.Nome);
            if (erro is not null)
                return Results.BadRequest(new ErrorResponseDTO(StatusCodes.Status400BadRequest, erro));

            Template template = new()
            {
                Nome = request.Nome.Trim(),
                SeletoresPaginacao = TemplateResponseMapping.ParaDominio(request.SeletoresPaginacao),
                SeletoresGrupoProdutos = TemplateResponseMapping.ParaDominio(request.SeletoresGrupoProdutos),
                SeletoresTitulo = TemplateResponseMapping.ParaDominio(request.SeletoresTitulo),
                SeletoresUrl = TemplateResponseMapping.ParaDominio(request.SeletoresUrl),
                SeletoresImagem = TemplateResponseMapping.ParaDominio(request.SeletoresImagem),
                SeletoresPreco = TemplateResponseMapping.ParaDominio(request.SeletoresPreco),
                SeletoresProdutoIndisponivel = TemplateResponseMapping.ParaDominio(request.SeletoresProdutoIndisponivel),
                SeletoresSemResultados = TemplateResponseMapping.ParaDominio(request.SeletoresSemResultados),
                SeletoresSemProximaPagina = TemplateResponseMapping.ParaDominio(request.SeletoresSemProximaPagina)
            };

            await using IDbContextTransaction transaction =
                await db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

            await db.Templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            await db.OutboxAlteracoes.AddAsync(OutboxAlteracao.ParaTemplateSalvo(template, template.Id), cancellationToken).ConfigureAwait(false);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

            return Results.Ok(template.ParaResponse());
        }

        internal static string? Validar(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                return "O nome do template é obrigatório";
            if (nome.Length > 50)
                return "O nome do template deve ter no máximo 50 caracteres";
            return null;
        }
    }
}
