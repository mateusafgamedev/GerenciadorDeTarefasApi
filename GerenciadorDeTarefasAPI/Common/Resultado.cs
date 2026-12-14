namespace GerenciadorDeTarefasAPI.Common
{

    public enum TipoDeErro { Validacao, NaoEncontrado, Inesperado }

    public class Resultado
    {
        public TipoDeErro? Tipo { get; private init; }
        public string? Mensagem { get; private init; }
        public Dictionary<string, List<string>> Erros { get; private init; } = new();
        public bool Sucesso => Tipo is null;

        public static Resultado Ok(string? mensagem = null) => new() { Mensagem = mensagem };
        public static Resultado Falha(TipoDeErro tipo, string mensagem) => 
            new() { Tipo = tipo, Mensagem = mensagem };

        public static Resultado FalhaValidacao(Dictionary<string, List<string>> Erros) => 
            new() { Tipo = TipoDeErro.Validacao, Mensagem = "Verifique os campos informados.", Erros = Erros };



    }
}
