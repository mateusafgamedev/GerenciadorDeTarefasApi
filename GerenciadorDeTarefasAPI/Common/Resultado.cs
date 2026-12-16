namespace GerenciadorDeTarefasAPI.Common
{

    public enum TipoDeErro { Validacao, NaoEncontrado, Inesperado }

    public class Resultado
    {
        public TipoDeErro? Tipo { get; protected init; }
        public string? Mensagem { get; protected init; }
        public Dictionary<string, List<string>> Erros { get; protected init; } = new();
        public bool Sucesso => Tipo is null;

        public static Resultado Ok(string? mensagem = null) => new() { Mensagem = mensagem };
        public static Resultado Falha(TipoDeErro tipo, string mensagem) => 
            new() { Tipo = tipo, Mensagem = mensagem };

        public static Resultado FalhaValidacao(Dictionary<string, List<string>> Erros) => 
            new() { Tipo = TipoDeErro.Validacao, Mensagem = "Verifique os campos informados.", Erros = Erros };
    }

    public class Resultado<T> : Resultado
    {
        public T? Valor { get; private init; }
        public static Resultado<T> Ok(T valor, string? mensagem = null) =>
            new() { Valor = valor, Mensagem = mensagem };
        public new static Resultado<T> Falha(TipoDeErro tipo, string mensagem) =>
            new() { Tipo = tipo, Mensagem = mensagem };
    }
}
