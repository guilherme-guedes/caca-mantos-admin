using CacaMantos.Admin.Core.Dominio.Entidades;
using CacaMantos.Admin.Outbox.Consumidor.Aplicacao;
using CacaMantos.Admin.Outbox.Consumidor.Aplicacao.Cache;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Shouldly;

namespace CacaMantos.Admin.Outbox.UnitTests.Consumidor.Aplicacao.Cache
{
    public class ProcessarAlteracaoCacheHandlerTest
    {
        private readonly Mock<IProcessadorCache> lojaMock = new();
        private readonly Mock<IProcessadorCache> templateMock = new();
        private readonly Mock<IProcessadorCache> timeMock = new();

        [Fact]
        public async Task Deve_Rotear_Loja_Salva_Para_Processador_Loja()
        {
            ProcessarAlteracaoCacheHandler handler = CriarHandler();
            ReadOnlyMemory<byte> corpo = new([1, 2, 3]);

            await handler.ExecutarAsync(OutboxAlteracao.TipoLojaSalva, corpo);

            lojaMock.Verify(p => p.Salvar(corpo, It.IsAny<CancellationToken>()), Times.Once);
            templateMock.Verify(p => p.Salvar(It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()), Times.Never);
            timeMock.Verify(p => p.Salvar(It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Deve_Rotear_Template_Salvo_Para_Processador_Template()
        {
            ProcessarAlteracaoCacheHandler handler = CriarHandler();
            ReadOnlyMemory<byte> corpo = new([1, 2, 3]);

            await handler.ExecutarAsync(OutboxAlteracao.TipoTemplateSalvo, corpo);

            templateMock.Verify(p => p.Salvar(corpo, It.IsAny<CancellationToken>()), Times.Once);
            lojaMock.Verify(p => p.Salvar(It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()), Times.Never);
            timeMock.Verify(p => p.Salvar(It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Deve_Rotear_Time_Salvo_Para_Processador_Time()
        {
            ProcessarAlteracaoCacheHandler handler = CriarHandler();
            ReadOnlyMemory<byte> corpo = new([1, 2, 3]);

            await handler.ExecutarAsync(OutboxAlteracao.TipoTimeSalvo, corpo);

            timeMock.Verify(p => p.Salvar(corpo, It.IsAny<CancellationToken>()), Times.Once);
            lojaMock.Verify(p => p.Salvar(It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()), Times.Never);
            templateMock.Verify(p => p.Salvar(It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Deve_Ignorar_Tipo_Desconhecido_Sem_Retry()
        {
            ProcessarAlteracaoCacheHandler handler = CriarHandler();

            await handler.ExecutarAsync("tipo.desconhecido", new ReadOnlyMemory<byte>([1]));

            lojaMock.Verify(p => p.Salvar(It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()), Times.Never);
            templateMock.Verify(p => p.Salvar(It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()), Times.Never);
            timeMock.Verify(p => p.Salvar(It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Deve_Lancar_Excecao_Para_Tipo_Desconhecido_Com_Retry()
        {
            ProcessarAlteracaoCacheHandler handler = CriarHandler();

            InvalidOperationException excecao = await Should.ThrowAsync<InvalidOperationException>(
                () => handler.ExecutarAsync("tipo.desconhecido", new ReadOnlyMemory<byte>([1]), tentativas: 1));

            excecao.Message.ShouldBe("Tipo tipo.desconhecido inválido para mensagem em retry.");
        }

        private ProcessarAlteracaoCacheHandler CriarHandler() => new(
            new Dictionary<string, IProcessadorCache>
            {
                [OutboxAlteracao.TipoLojaSalva] = lojaMock.Object,
                [OutboxAlteracao.TipoTimeSalvo] = timeMock.Object,
                [OutboxAlteracao.TipoTemplateSalvo] = templateMock.Object
            },
            NullLogger<ProcessarAlteracaoCacheHandler>.Instance);
    }
}
