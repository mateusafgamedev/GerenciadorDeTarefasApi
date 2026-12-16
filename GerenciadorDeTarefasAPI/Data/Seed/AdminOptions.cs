namespace GerenciadorDeTarefasAPI.Data.Seed
{
    public class AdminOptions
    {

        public string? Nome { get; set; }
        public string? Sobrenome { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Senha { get; set; }

        public bool EstaCompleto() => 
            new[] { Nome, Sobrenome, Username, Email, Senha }
            .All(x => !string.IsNullOrWhiteSpace(x));
    }
}
