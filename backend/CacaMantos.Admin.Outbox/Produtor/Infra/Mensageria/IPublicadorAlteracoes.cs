using CacaMantos.Admin.Core.Dominio.Entidades;

namespace CacaMantos.Admin.Outbox.Produtor.Infra.Mensageria
{
    public interface IPublicadorAlteracoes
    {
        Task PublicarAsync(OutboxAlteracao alteracao, CancellationToken cancellationToken = default);
    }
}
