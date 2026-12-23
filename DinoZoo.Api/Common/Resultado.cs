namespace DinoZoo.Api.Common
{
    public class Resultado<T> where T : class
    {
        public bool Sucesso { get; }
        public T? Dados { get; }
        public string? Erro { get; }
        public TipoErro? TipoErro { get; }

        private Resultado(bool sucesso, T? dados, string? erro, TipoErro? tipoErro)
        {
            Sucesso = sucesso;
            Dados = dados;
            Erro = erro;
            TipoErro = tipoErro;
        }

        public static Resultado<T> Ok(T dados)
        {
            ArgumentNullException.ThrowIfNull(dados);

            return new Resultado<T>(true, dados, null, null);
        }
        public static Resultado<T> Falha(string erro, TipoErro tipo)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(erro);

            return new Resultado<T>(false, null, erro, tipo);
        }
    }
}
