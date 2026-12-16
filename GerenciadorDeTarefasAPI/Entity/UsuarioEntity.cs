using GerenciadorDeTarefasAPI.Common;
using Microsoft.AspNetCore.Identity;

namespace GerenciadorDeTarefasAPI.Entity
{
    public class UsuarioEntity : IdentityUser<Guid>
    {
        public string Nome { get; set; } = string.Empty;
        public string Sobrenome { get; set; } = string.Empty;
        public TimeOnly? PeriodoDeAtividadeInicio { get; set; }
        public TimeOnly? PeriodoDeAtividadeFim { get; set; }
        public bool ContaAtiva { get; set; } = true;
        public DateOnly DataDeCadastro { get; set; } = DataDeHoje.Data;
        public List<AtividadeEntity> Atividades { get; set; } = new();

    }
}
