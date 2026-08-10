namespace CacaMantos.Admin.Core.Dominio
{
    public sealed class Result
    {
        public bool Sucesso { get; }
        public bool Falhou => !Sucesso;
        public string? Erro { get; }

        private Result(bool sucesso, string? erro)
        {
            Sucesso = sucesso;
            Erro = erro;
        }

        public static Result Ok() => new(true, null);
        public static Result Falha(string erro) => new(false, erro);
    }

    public sealed class Result<T>
    {
        public bool Sucesso { get; }
        public bool Falhou => !Sucesso;
        public T? Valor { get; }
        public string? Erro { get; }

        private Result(T valor)
        {
            Sucesso = true;
            Valor = valor;
        }

        private Result(string erro)
        {
            Sucesso = false;
            Erro = erro;
        }

        public static Result<T> Ok(T valor) => new(valor);
        public static Result<T> Falha(string erro) => new(erro);
    }
}
