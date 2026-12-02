using GerenciadorDeTarefasAPI.Entity;

namespace GerenciadorDeTarefasAPI.Dtos
{
    public class CriaUsuarioDto
    {
        public string Nome { get; set; } = string.Empty;
        public string Sobrenome { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public int Idade { get; set; } 
        public TimeOnly? PeriodoDeAtividadeInicio { get; set; }
        public TimeOnly? PeriodoDeAtividadeFim { get; set; }
        public DateTime DataDeCadastro { get; set; } = DateTime.Now;
        public List<AtividadeEntity> Atividades { get; set; } = new();
    }
}
