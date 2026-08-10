namespace CacaMantos.Admin.Outbox.Consumidor.Aplicacao.Cache
{
    internal interface IProcessadorCache
    {
        Task Salvar(ReadOnlyMemory<byte> corpoMensagem, CancellationToken cancellationToken = default);
    }
}
