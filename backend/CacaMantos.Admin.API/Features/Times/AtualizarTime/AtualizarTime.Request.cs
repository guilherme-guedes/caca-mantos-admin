namespace CacaMantos.Admin.API.Features.Times.AtualizarTime
{
    public sealed record AtualizarTimeRequest(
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
