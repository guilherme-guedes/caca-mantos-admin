using CacaMantos.Admin.Core.Dominio.Enums;

namespace CacaMantos.Admin.Core.Dominio.VOs
{
    public sealed record Seletor(TipoSeletor Tipo, string Expressao, int Prioridade);
}
