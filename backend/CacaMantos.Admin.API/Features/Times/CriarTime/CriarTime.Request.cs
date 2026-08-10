using CacaMantos.Admin.API.Features.Times;
namespace CacaMantos.Admin.API.Features.Times.CriarTime
{
    public sealed record CriarTimeRequest(
        string Nome,
        string Identificador,
        string NomeBusca,
        IList<string> Termos,
        bool Destaque,
        bool Ativo,
        bool Principal,
        IList<string> Homonimos,
        string? TimePrincipal);
}
