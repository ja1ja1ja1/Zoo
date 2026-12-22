namespace DinoZoo.Api.Common
{
    public class Resultado<T> where T : class
    {
        public bool Sucesso { get; }
        public T? Dados { get; }
        public string? Erro { get; }

        private Resultado(bool sucesso, T? dados, string? erro)
        {
            Sucesso = sucesso;
            Dados = dados;
            Erro = erro;
        }

        public static Resultado<T> Ok(T dados)
        {
            ArgumentNullException.ThrowIfNull(dados);

            return new Resultado<T>(true, dados, null);
        }
        public static Resultado<T> Falha(string erro)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(erro);

            return new Resultado<T>(false, null, erro);
        }
    }
}
